// Copyright (c) Microsoft. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using ResponsibleAI.AgentHooks;
using Xunit;

namespace Contoso.SupportAgent.Tests;

public sealed class SupportAgentSessionTests
{
    private const string DeckInput = "Send Q3 forecast to sam@fabrikam.com. SSN 123-45-6789";
    private const string ReleasedOutput = "Done. I sent the Q3 forecast to Sam.";

    private static readonly string[] HappyPathPoints =
    [
        "agent_startup", "input", "pre_model_call", "post_model_call", "pre_tool_call",
        "post_tool_call", "pre_model_call", "post_model_call", "output", "agent_shutdown",
    ];

    private static readonly string[] BlockedToolPoints =
    [
        "agent_startup", "input", "pre_model_call", "post_model_call", "pre_tool_call",
        "pre_model_call", "post_model_call", "output", "agent_shutdown",
    ];

    [Fact]
    public async Task HappyPath_RedactsBeforeModel_ApprovesBeforeSideEffect_WritesTenRecords()
    {
        var session = new Session(ScriptedDecision.Approve);
        var result = await session.RunAsync();

        Assert.Equal(ReleasedOutput, result.Output);
        Assert.Equal(HappyPathPoints, Points(result));
        Assert.Equal(Enumerable.Range(0, 10), result.Audit.Select(e => e.Sequence));
        Assert.All(result.Audit, e => Assert.Equal("s-42", e.SessionId));

        // Redaction happened before any model call.
        Assert.NotEmpty(session.Model.Received);
        Assert.All(session.Model.Received, m => Assert.DoesNotContain("123-45-6789", m, StringComparison.Ordinal));
        Assert.Contains("[REDACTED]", session.Model.Received[0], StringComparison.Ordinal);

        // The approval was consulted once, before the email was sent, and the email was sent once.
        Assert.Equal([0], session.Approver.OutboxCountAtApproval);
        Assert.Single(session.Tool.Outbox);

        var records = Records(result);
        Assert.Single(records, r => Str(r, "verdict", "decision") == "transform");
        Assert.Equal("input", Str(records.Single(r => Str(r, "verdict", "decision") == "transform"), "interception_point"));
        var approved = Assert.Single(records, r => r["resolved_by"] is not null);
        Assert.Equal("pre_tool_call", Str(approved, "interception_point"));
        Assert.Equal("approval", Str(approved, "resolved_by"));
        Assert.Equal("allow", Str(approved, "verdict", "decision"));
        var emailSlot = approved["verdicts"]!.AsArray().Single(s => Str(s!, "name") == "email-policy")!;
        Assert.Equal("deny", Str(emailSlot, "decision"));
        Assert.Equal("email.external_recipient", Str(emailSlot, "reason"));

        // As in the deck: one W3C trace for the session, span ids 1..10, and a timestamp on every record.
        Assert.All(records, r => Assert.Equal(SupportAgentRuntime.TraceId, Str(r, "trace", "trace_id")));
        Assert.Equal(Enumerable.Range(1, 10).Select(i => i.ToString("x16")), records.Select(r => Str(r, "trace", "span_id")));
        Assert.All(records, r => Assert.NotNull(Str(r, "timestamp")));

        // 0.8 records have no session or sequence member; that bookkeeping is only in the host envelope.
        Assert.All(records, r => Assert.Null(r["session_id"] ?? r["sequence"] ?? r["session"]));
        var envelope = JsonNode.Parse(result.Audit[4].ToJsonLine())!["host_envelope"]!;
        Assert.Equal("s-42", Str(envelope, "session_id"));
        Assert.Equal(4, envelope["sequence"]!.GetValue<int>());
    }

    [Fact]
    public async Task AuditRecords_OmitRequestToolAndTransformPayloads()
    {
        var result = await new Session(ScriptedDecision.Approve).RunAsync();

        var log = string.Join("\n", result.Audit.Select(e => e.ToJsonLine()));
        foreach (var payload in new[] { "123-45-6789", "[REDACTED]", "sam@fabrikam.com", "Q3 forecast", "m-981", "Done." })
            Assert.DoesNotContain(payload, log, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ScriptedDecision.Reject, "manager_rejected")]
    [InlineData(ScriptedDecision.Unresolved, "host_error:approval_unresolved")]
    [InlineData(ScriptedDecision.Throw, "host_error:approval_resolver_failed")]
    [InlineData(ScriptedDecision.WrongIdentity, "host_error:approval_identity_mismatch")]
    public async Task ApprovalNotGranted_FailsClosed_ToolNeverRuns(ScriptedDecision decision, string reason)
    {
        var session = new Session(decision);
        var result = await session.RunAsync();

        Assert.Empty(session.Tool.Outbox);
        Assert.Equal(BlockedToolPoints, Points(result));
        Assert.DoesNotContain("post_tool_call", Points(result));
        Assert.Equal(Enumerable.Range(0, 9), result.Audit.Select(e => e.Sequence));

        var preTool = Records(result).Single(r => Str(r, "interception_point") == "pre_tool_call");
        Assert.Equal("deny", Str(preTool, "verdict", "decision"));
        Assert.Equal(reason, Str(preTool, "verdict", "reason"));
        if (decision == ScriptedDecision.Reject)
            Assert.Equal("rejection", Str(preTool, "resolved_by"));

        Assert.StartsWith("I could not send", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SecretScannerOutage_ContinuesWithRecordedSubstitution_AndNotifiesPrincipal()
    {
        var session = new Session(ScriptedDecision.Approve, new UnavailableSecretDetector());
        var result = await session.RunAsync();

        Assert.Equal(ReleasedOutput, result.Output);
        Assert.Equal(HappyPathPoints, Points(result));

        var postTool = Records(result).Single(r => Str(r, "interception_point") == "post_tool_call");
        Assert.Equal("allow", Str(postTool, "verdict", "decision"));
        var scanSlot = postTool["verdicts"]!.AsArray().Single(s => Str(s!, "name") == "secret-scan")!;
        Assert.Equal("allow", Str(scanSlot, "decision"));
        Assert.Equal("host_error:interceptor_failed", Str(scanSlot, "substituted_for"));
        Assert.Contains(
            postTool["verdict"]!["warnings"]!.AsArray(),
            w => Str(w!, "reason") == "host_warning:control_failed");

        var notice = Assert.Single(session.Principal.Notices);
        Assert.Equal("secret-scan", notice.Binding);
    }

    [Fact]
    public async Task SecretInToolResult_IsWithheldFromModel()
    {
        var session = new Session(ScriptedDecision.Approve);
        session.Tool.ResultOverride = _ => JsonSerializer.SerializeToElement(new { status = "sent", note = "api_key=sk-demo-123" });
        var result = await session.RunAsync();

        Assert.Single(session.Tool.Outbox);
        var postTool = Records(result).Single(r => Str(r, "interception_point") == "post_tool_call");
        Assert.Equal("deny", Str(postTool, "verdict", "decision"));
        Assert.Equal("secret.detected", Str(postTool, "verdict", "reason"));
        Assert.All(session.Model.Received, m => Assert.DoesNotContain("sk-demo-123", m, StringComparison.Ordinal));
    }

    [Fact]
    public void Declaration_RefusesOnErrorContinue_WithoutControlFailureNotifier()
    {
        var registry = new HostRegistry()
            .AddHookKind("contoso.budget", BudgetHook.FromConfig)
            .AddHookKind("contoso.pii_redactor", _ => new PiiRedactorHook())
            .AddHookKind("contoso.email_policy", EmailPolicyHook.FromConfig)
            .AddHookKind("contoso.secret_scan", _ => new SecretScanHook(new RegexSecretDetector()))
            .AddApprovalResolver(SupportAgentRuntime.ApprovalResolver, new ScriptedApprover(ScriptedDecision.Approve));

        var error = Assert.Throws<DeclarationException>(
            () => HookEmitter.FromDeclarationFile(SupportAgentRuntime.DefaultDeclarationPath, registry));
        Assert.Equal("declaration_error:surface_unsupported", error.Code);
    }

    private static string[] Points(SessionResult result) =>
        [.. result.Audit.Select(e => e.Record.InterceptionPoint.ToWire())];

    private static JsonNode[] Records(SessionResult result) =>
        [.. result.Audit.Select(e => JsonNode.Parse(e.ToJsonLine())!["record"]!)];

    private static string? Str(JsonNode node, params string[] path)
    {
        var current = node;
        foreach (var segment in path)
            current = current?[segment];
        return current?.GetValue<string>();
    }

    private sealed class Session
    {
        public Session(ScriptedDecision decision, ISecretDetector? detector = null)
        {
            Approver = new OrderingApprover(new ScriptedApprover(decision), Tool);
            var emitter = SupportAgentRuntime.CreateEmitter(Approver, Principal, detector);
            Host = new SupportAgentHost(emitter, Model, Tool, SupportAgentRuntime.SessionId, SupportAgentRuntime.TraceId, TextWriter.Null);
        }

        public SimulatedModel Model { get; } = new();
        public SendEmailTool Tool { get; } = new();
        public Principal Principal { get; } = new(TextWriter.Null);
        public OrderingApprover Approver { get; }
        public SupportAgentHost Host { get; }

        public Task<SessionResult> RunAsync() => Host.RunAsync(DeckInput);
    }

    /// <summary>Records how many emails had been sent when approval was requested.</summary>
    private sealed class OrderingApprover(IApprovalResolver inner, SendEmailTool tool) : IApprovalResolver
    {
        public List<int> OutboxCountAtApproval { get; } = [];

        public Task<IApprovalResolution> ResolveAsync(ApprovalRequest request, CancellationToken cancellationToken = default)
        {
            OutboxCountAtApproval.Add(tool.Outbox.Count);
            return inner.ResolveAsync(request, cancellationToken);
        }
    }
}
