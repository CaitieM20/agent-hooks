// Copyright (c) Microsoft. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

/// <summary>
/// One audit-log line: the SDK's payload-free <see cref="InterceptionRecord" /> next to a <c>host_envelope</c> holding the
/// host's own bookkeeping. Agent Hooks 0.8 has no session or sequence member in requests or records (only
/// <c>timestamp</c> and an optional <c>trace</c>), so the session id and emission counter live outside the record.
/// </summary>
public sealed record AuditEntry(string SessionId, int Sequence, InterceptionRecord Record)
{
    public string ToJsonLine() => new JsonObject
    {
        ["host_envelope"] = new JsonObject { ["session_id"] = SessionId, ["sequence"] = Sequence },
        ["record"] = HookSerializer.Serialize(Record),
    }.ToJsonString();
}

/// <summary>The principal channel: where the host tells the user that a control failed and it continued (§6.3.1).</summary>
public sealed class Principal(TextWriter output)
{
    private readonly List<ControlFailureNotice> _notices = [];

    public IReadOnlyList<ControlFailureNotice> Notices => _notices;

    public void Notify(ControlFailureNotice notice)
    {
        _notices.Add(notice);
        output.WriteLine($"  ! control failed, host continued: {notice.Message}");
    }
}

/// <summary>What one session produced, for the console and for tests.</summary>
public sealed record SessionResult(string? Output, string? BlockedReason, IReadOnlyList<AuditEntry> Audit);

/// <summary>
/// The support-agent host (framework "contoso_host"). It owns the agent loop, the model and the tool, emits every
/// interception point through the SDK, and enforces each combined verdict: a denied pre-call never dispatches, a denied
/// post-call result is discarded, and a transform's effective request is what flows downstream.
/// </summary>
public sealed class SupportAgentHost(
    HookEmitter emitter,
    IChatModel model,
    SendEmailTool sendEmail,
    string sessionId,
    string traceId,
    TextWriter log,
    Func<DateTimeOffset>? clock = null)
{
    private const int MaxModelTurns = 4;

    private readonly List<AuditEntry> _audit = [];
    private readonly Func<DateTimeOffset> _clock = clock ?? (() => DateTimeOffset.UtcNow);
    private int _sequence;
    private int _toolCalls;
    private int _errors;

    public async Task<SessionResult> RunAsync(string userInput, CancellationToken cancellationToken = default)
    {
        var started = _clock();
        string? output = null;
        string? blocked = null;

        var startup = await EmitAsync((now, trace) => new AgentStartupRequest
        {
            Timestamp = now,
            Trace = trace,
            AgentInit = new AgentInit { ToolsRegistered = [SendEmailTool.Name] },
        }, cancellationToken);

        if (!startup.Proceeds)
            blocked = Block(startup.Verdict);
        else
            (output, blocked) = await RunTurnAsync(userInput, cancellationToken);

        await EmitAsync((now, trace) => new AgentShutdownRequest
        {
            Timestamp = now,
            Trace = trace,
            Summary = new AgentShutdownSummary
            {
                Reason = blocked is null ? SummaryReason.Completed : SummaryReason.Error,
                ToolCalls = _toolCalls,
                Errors = _errors,
                DurationSeconds = Math.Round((_clock() - started).TotalSeconds, 3),
            },
        }, cancellationToken);

        return new SessionResult(output, blocked, _audit);
    }

    private async Task<(string? Output, string? Blocked)> RunTurnAsync(string userInput, CancellationToken ct)
    {
        var input = await EmitAsync((now, trace) => new AgentInputRequest
        {
            Timestamp = now,
            Trace = trace,
            Input = new AgentInput { Content = JsonSerializer.SerializeToElement(userInput), Role = AgentInputRole.User },
        }, ct);
        if (!input.Proceeds)
            return (null, Block(input.Verdict));

        // From here on only the effective (possibly transformed) input exists for the agent.
        var messages = new List<ModelMessage> { new() { Role = "user", Content = input.Request.Input.Content } };

        for (var turn = 0; turn < MaxModelTurns; turn++)
        {
            var pre = await EmitAsync((now, trace) => new PreModelCallRequest
            {
                Timestamp = now,
                Trace = trace,
                Model = new ModelInfo { Id = model.Id },
                Messages = [.. messages],
            }, ct);
            if (!pre.Proceeds)
                return (null, Block(pre.Verdict));

            var response = await model.CompleteAsync(pre.Request.Messages, ct);

            var post = await EmitAsync((now, trace) => new PostModelCallRequest
            {
                Timestamp = now,
                Trace = trace,
                Model = new ModelInfo { Id = model.Id },
                Response = response,
            }, ct);
            if (!post.Proceeds)
                return (null, Block(post.Verdict)); // §6.1: discard the response; never re-run the model.

            response = post.Request.Response;
            messages = [.. pre.Request.Messages, Assistant(response)];

            if (response.ToolCalls.Length == 0)
                return await ReleaseAsync(response.Content, ct);

            foreach (var call in response.ToolCalls)
                messages.Add(await CallToolAsync(call, ct));
        }

        return (null, Block("budget.model_turns", "The agent did not finish within its turn limit."));
    }

    private async Task<ModelMessage> CallToolAsync(ToolCallRequest requested, CancellationToken ct)
    {
        var toolCall = new ToolCall { Id = requested.Id ?? $"call-{_sequence}", Name = requested.Name, Args = requested.Args };
        var pre = await EmitAsync((now, trace) => new PreToolCallRequest { Timestamp = now, Trace = trace, ToolCall = toolCall }, ct);
        if (!pre.Proceeds)
        {
            // §6.2: the tool never runs, no post_tool_call is emitted, and the model sees a tool error.
            _errors++;
            log.WriteLine($"     host: {toolCall.Name} was not called ({pre.Verdict.Reason})");
            return ToolMessage(toolCall.Id, new { error = "blocked", reason = pre.Verdict.Reason });
        }

        toolCall = pre.Request.ToolCall;
        if (toolCall.Name != SendEmailTool.Name)
            return ToolMessage(toolCall.Id, new { error = "unknown_tool" });

        _toolCalls++;
        var started = _clock();
        var value = sendEmail.Invoke(toolCall.Args);
        log.WriteLine($"     host: called {toolCall.Name} (simulated)");

        var post = await EmitAsync((now, trace) => new PostToolCallRequest
        {
            Timestamp = now,
            Trace = trace,
            ToolCall = toolCall,
            ToolResult = new ToolResult { Value = value, IsError = false, DurationMs = (long)(_clock() - started).TotalMilliseconds },
        }, ct);
        if (!post.Proceeds)
        {
            // §6.1: the side effect already happened; the result is discarded and never re-executed.
            _errors++;
            return ToolMessage(toolCall.Id, new { error = "result_withheld", reason = post.Verdict.Reason });
        }

        return new ModelMessage
        {
            Role = "tool",
            Content = post.Request.ToolResult.Value,
            AdditionalProperties = { ["tool_call_id"] = JsonSerializer.SerializeToElement(toolCall.Id) },
        };
    }

    private async Task<(string? Output, string? Blocked)> ReleaseAsync(JsonElement content, CancellationToken ct)
    {
        var output = await EmitAsync(
            (now, trace) => new AgentOutputRequest { Timestamp = now, Trace = trace, Output = new AgentOutput { Content = content } }, ct);
        if (!output.Proceeds)
            return (null, Block(output.Verdict));
        var released = output.Request.Output.Content;
        return (released.ValueKind == JsonValueKind.String ? released.GetString() : released.GetRawText(), null);
    }

    // SDK FRICTION: the request types do share IAgentContext, but it is an empty marker interface with no Timestamp or
    // Trace, so a generic helper cannot set them; each call site does it through this factory lambda.
    private async Task<EmitResult<T>> EmitAsync<T>(Func<DateTimeOffset, HookTraceContext, T> create, CancellationToken ct)
        where T : class
    {
        var sequence = _sequence++;
        // 0.8 contexts carry no session or sequence; timestamp and the W3C trace are the on-the-wire correlation (§4.1).
        // As in the deck: one trace id for the session, span ids 1..10 for emissions #0..#9.
        var request = create(_clock(), new HookTraceContext { TraceId = traceId, SpanId = (sequence + 1).ToString("x16") });

        var result = await emitter.EmitAsync(request, ct);
        var entry = new AuditEntry(sessionId, sequence, result.Record);
        _audit.Add(entry);
        log.WriteLine(Describe(entry, result.Verdict));
        return result;
    }

    private string Block(HookVerdict verdict) => Block(verdict.Reason ?? "blocked", verdict.Message);

    private string Block(string reason, string? message)
    {
        _errors++;
        log.WriteLine($"     host: blocked ({reason}){(message is null ? "" : $": {message}")}");
        return reason;
    }

    private static ModelMessage Assistant(ModelResponse response)
    {
        var message = new ModelMessage { Role = "assistant", Content = response.Content };
        if (response.ToolCalls.Length > 0)
            message.AdditionalProperties["tool_calls"] = JsonSerializer.SerializeToElement(HookSerializer.Serialize(response).AsObject()["tool_calls"]);
        return message;
    }

    private static ModelMessage ToolMessage(string id, object content) => new()
    {
        Role = "tool",
        Content = JsonSerializer.SerializeToElement(content),
        AdditionalProperties = { ["tool_call_id"] = JsonSerializer.SerializeToElement(id) },
    };

    private static string Describe(AuditEntry entry, HookVerdict verdict)
    {
        var r = entry.Record;
        var slots = string.Join(", ", (r.Verdicts ?? []).Select(s =>
            $"{s.Name}={s.Decision.ToWire()}{(s.Reason is null ? "" : $"({s.Reason})")}{(s.SubstitutedFor is null ? "" : $" substituted_for {s.SubstitutedFor}")}"));
        var extra = r.ResolvedBy is null ? "" : $" resolved_by={r.ResolvedBy}";
        return $"#{entry.Sequence} {r.InterceptionPoint.ToWire(),-16} {verdict.Decision.ToWire(),-9}{(verdict.Reason is null ? "" : $" {verdict.Reason}")}{extra}  [{slots}]";
    }
}
