// Copyright (c) Microsoft. All rights reserved.

using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

/// <summary>
/// Wires the host's code (interceptor kinds, the approval resolver, the control-failure channel) to the operator's
/// declaration file. Binding order, points, composition, mode and on_error all come from the declaration.
/// </summary>
public static class SupportAgentRuntime
{
    /// <summary>Host bookkeeping: the session this run represents. Not a 0.8 wire field.</summary>
    public const string SessionId = "s-42";

    /// <summary>The W3C trace id the deck shows for session s-42; each interception gets its own span id.</summary>
    public const string TraceId = "4bf92f3577b34da6a3ce929d0e0e4736";

    /// <summary>The approval resolver name the declaration refers to.</summary>
    public const string ApprovalResolver = "manager-approval";

    public static string DefaultDeclarationPath => Path.Combine(AppContext.BaseDirectory, "support-agent.hooks.json");

    public static HookEmitter CreateEmitter(
        IApprovalResolver approver,
        Principal principal,
        ISecretDetector? secretDetector = null,
        string? declarationPath = null) =>
        HookEmitter.FromDeclarationFile(
            declarationPath ?? DefaultDeclarationPath,
            new HostRegistry()
                .AddHookKind("contoso.budget", BudgetHook.FromConfig)
                .AddHookKind("contoso.pii_redactor", _ => new PiiRedactorHook())
                .AddHookKind("contoso.email_policy", EmailPolicyHook.FromConfig)
                .AddHookKind("contoso.secret_scan", _ => new SecretScanHook(secretDetector ?? new RegexSecretDetector()))
                .AddApprovalResolver(ApprovalResolver, approver)
                .OnControlFailure(principal.Notify));
}
