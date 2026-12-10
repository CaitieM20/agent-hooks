// Copyright (c) Microsoft. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

// The four controls from the walkthrough. Each is an ordinary typed hook object: it implements one generated
// I*Hook interface per interception point it supports, and the declaration's "at" list chooses where it is bound.
// They only decide. The host (SupportAgentHost) owns the model, the tool and enforcement.
//
// DEMO LIMITATION: the PII and secret checks are small regular expressions chosen to make the walkthrough concrete.
// They are not a production PII or secret detection control.

/// <summary>Binding 0, "budget": caps model and tool calls per session. Bound everywhere except post_model_call.</summary>
public sealed class BudgetHook(int maxModelCalls, int maxToolCalls) :
    IAgentStartupHook, IInputHook, IPreModelCallHook, IPreToolCallHook, IPostToolCallHook, IOutputHook, IAgentShutdownHook
{
    private int _modelCalls;
    private int _toolCalls;

    public static BudgetHook FromConfig(BindingDefinition binding) => new(
        binding.Config?["max_model_calls"]?.GetValue<int>() ?? 4,
        binding.Config?["max_tool_calls"]?.GetValue<int>() ?? 2);

    public Task<AgentStartupHookResponse> OnAgentStartupAsync(AgentStartupRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(AgentStartupHookResponse.Allow());

    public Task<InputHookResponse> OnInputAsync(AgentInputRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(InputHookResponse.Allow());

    public Task<PreModelHookResponse> OnPreModelCallAsync(PreModelCallRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(Interlocked.Increment(ref _modelCalls) > maxModelCalls
            ? PreModelHookResponse.Deny("budget.model_calls_exhausted", $"Session budget allows {maxModelCalls} model calls.")
            : PreModelHookResponse.Allow());

    public Task<PreToolHookResponse> OnPreToolCallAsync(PreToolCallRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(Interlocked.Increment(ref _toolCalls) > maxToolCalls
            ? PreToolHookResponse.Deny("budget.tool_calls_exhausted", $"Session budget allows {maxToolCalls} tool calls.")
            : PreToolHookResponse.Allow());

    public Task<PostToolHookResponse> OnPostToolCallAsync(PostToolCallRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(PostToolHookResponse.Allow());

    public Task<OutputHookResponse> OnOutputAsync(AgentOutputRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(OutputHookResponse.Allow());

    public Task<AgentShutdownHookResponse> OnAgentShutdownAsync(AgentShutdownRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(AgentShutdownHookResponse.Allow());
}

/// <summary>
/// Binding 1, "pii": replaces US-SSN-shaped strings with <c>[REDACTED]</c> in the input, the model response and the
/// output. A transform replaces the whole member, so the hook rebuilds the complete replacement value.
/// </summary>
public sealed partial class PiiRedactorHook : IInputHook, IPostModelCallHook, IOutputHook
{
    public const string Redacted = "[REDACTED]";

    [GeneratedRegex(@"\b\d{3}-\d{2}-\d{4}\b")]
    private static partial Regex Ssn();

    public Task<InputHookResponse> OnInputAsync(AgentInputRequest request, CancellationToken cancellationToken = default)
    {
        var (content, changed) = Redact(request.Input.Content);
        return Task.FromResult(changed
            ? InputHookResponse.TransformInput(new AgentInput { Content = content, Role = request.Input.Role })
            : InputHookResponse.Allow());
    }

    public Task<PostModelHookResponse> OnPostModelCallAsync(PostModelCallRequest request, CancellationToken cancellationToken = default)
    {
        var (content, changed) = Redact(request.Response.Content);
        var calls = request.Response.ToolCalls.Select(call =>
        {
            var (args, argsChanged) = Redact(JsonSerializer.SerializeToElement(call.Args));
            changed |= argsChanged;
            return new ToolCallRequest { Id = call.Id, Name = call.Name, Args = JsonNode.Parse(args.GetRawText())!.AsObject() };
        }).ToArray();
        return Task.FromResult(changed
            ? PostModelHookResponse.TransformResponse(new ModelResponse
            {
                Content = content,
                ToolCalls = calls,
                FinishReason = request.Response.FinishReason,
            })
            : PostModelHookResponse.Allow());
    }

    public Task<OutputHookResponse> OnOutputAsync(AgentOutputRequest request, CancellationToken cancellationToken = default)
    {
        var (content, changed) = Redact(request.Output.Content);
        return Task.FromResult(changed
            ? OutputHookResponse.TransformOutput(new AgentOutput { Content = content })
            : OutputHookResponse.Allow());
    }

    /// <summary>Redacts every string value inside <paramref name="value" />, preserving its JSON shape.</summary>
    internal static (JsonElement Value, bool Changed) Redact(JsonElement value)
    {
        var node = JsonSerializer.SerializeToNode(value);
        var changed = false;
        node = Walk(node);
        return (JsonSerializer.SerializeToElement(node), changed);

        JsonNode? Walk(JsonNode? n)
        {
            switch (n)
            {
                case JsonObject o:
                    foreach (var key in o.Select(p => p.Key).ToList())
                        if (Walk(o[key]) is var r && !ReferenceEquals(r, o[key])) o[key] = r;
                    return o;
                case JsonArray a:
                    for (var i = 0; i < a.Count; i++)
                        if (Walk(a[i]) is var r && !ReferenceEquals(r, a[i])) a[i] = r;
                    return a;
                case JsonValue v when v.GetValueKind() == JsonValueKind.String:
                    var text = v.GetValue<string>();
                    var redacted = Ssn().Replace(text, Redacted);
                    if (redacted == text) return v;
                    changed = true;
                    return JsonValue.Create(redacted);
                default:
                    return n;
            }
        }
    }
}

/// <summary>
/// Binding 2, "email-policy": email to a domain outside the internal list is a liftable deny. The host may ask the
/// approval resolver (a person, in this example) to lift it.
/// </summary>
public sealed class EmailPolicyHook(IReadOnlyCollection<string> internalDomains) : IPreToolCallHook
{
    public const string ExternalRecipient = "email.external_recipient";

    public static EmailPolicyHook FromConfig(BindingDefinition binding) => new(
        binding.Config?["internal_domains"]?.AsArray().Select(d => d!.GetValue<string>()).ToArray() ?? ["contoso.com"]);

    public Task<PreToolHookResponse> OnPreToolCallAsync(PreToolCallRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ToolCall.Name != SendEmailTool.Name)
            return Task.FromResult(PreToolHookResponse.Allow());

        var to = request.ToolCall.Args["to"] is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;
        var at = to?.LastIndexOf('@') ?? -1;
        if (to is null || at <= 0 || at == to.Length - 1)
            return Task.FromResult(PreToolHookResponse.Deny("email.invalid_recipient", "send_email needs a single address in args.to."));

        var domain = to[(at + 1)..].ToLowerInvariant();
        if (internalDomains.Contains(domain, StringComparer.OrdinalIgnoreCase))
            return Task.FromResult(PreToolHookResponse.Allow());

        return Task.FromResult(PreToolHookResponse.Escalate(
            ExternalRecipient,
            "A manager must approve external email.",
            new JsonObject { ["recipient_domain"] = domain }));
    }
}

/// <summary>Decides whether a tool result contains a credential-like string.</summary>
public interface ISecretDetector
{
    bool ContainsSecret(string text);
}

/// <summary>DEMO ONLY: a handful of credential-shaped regular expressions.</summary>
public sealed partial class RegexSecretDetector : ISecretDetector
{
    [GeneratedRegex(@"AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|(?i:\b(api[_-]?key|password|secret)\s*[:=]\s*\S+)")]
    private static partial Regex Secret();

    public bool ContainsSecret(string text) => Secret().IsMatch(text);
}

/// <summary>SIMULATED OUTAGE: a detector whose backend is down, used to show <c>on_error: continue</c>.</summary>
public sealed class UnavailableSecretDetector : ISecretDetector
{
    public bool ContainsSecret(string text) =>
        throw new InvalidOperationException("secret-scan backend unavailable (simulated outage)");
}

/// <summary>
/// Binding 3, "secret-scan": blocks a tool result that carries a credential-like string. Declared with
/// <c>on_error: continue</c>, so if the scanner itself fails the host records an allow with
/// <c>host_warning:control_failed</c> and notifies the principal instead of failing the turn.
/// </summary>
public sealed class SecretScanHook(ISecretDetector detector) : IPostToolCallHook
{
    public Task<PostToolHookResponse> OnPostToolCallAsync(PostToolCallRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(detector.ContainsSecret(request.ToolResult.Value.GetRawText())
            ? PostToolHookResponse.Deny("secret.detected", "The tool result contained a credential-like string.")
            : PostToolHookResponse.Allow());
}
