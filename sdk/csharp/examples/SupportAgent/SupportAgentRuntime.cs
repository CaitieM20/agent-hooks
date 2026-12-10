// Copyright (c) Microsoft. All rights reserved.

using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

/// <summary>
/// Wires the host's code (interceptor kinds, the approval resolver, the control-failure channel) to the operator's
/// declaration file. Binding order, points, composition, mode and on_error all come from the declaration.
/// </summary>
public static class SupportAgentRuntime
{
    public const string SessionId = "s-42";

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
                .AddApprovalResolver("human", approver)
                .OnControlFailure(principal.Notify));
}
