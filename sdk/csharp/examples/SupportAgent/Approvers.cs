// Copyright (c) Microsoft. All rights reserved.

using System.Text.Json;
using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

/// <summary>
/// The human-in-the-loop approval resolver. It shows the reviewer what the liftable deny is about and what the tool
/// call would do, then echoes the request's context identity through the SDK's Approve/Reject/Unresolved helpers.
/// </summary>
public sealed class ConsoleApprover(TextReader input, TextWriter output) : IApprovalResolver
{
    public async Task<IApprovalResolution> ResolveAsync(ApprovalRequest request, CancellationToken cancellationToken = default)
    {
        output.WriteLine();
        output.WriteLine("  ┌─ Approval needed ──────────────────────────────────────────");
        output.WriteLine($"  │ point:   {request.InterceptionPoint.ToWire()}");
        output.WriteLine($"  │ reason:  {Member(request.Verdict, "reason")}");
        output.WriteLine($"  │ message: {Member(request.Verdict, "message")}");
        if (request.Context is PreToolCallRequest tool)
        {
            output.WriteLine($"  │ tool:    {tool.ToolCall.Name} (id {tool.ToolCall.Id})");
            output.WriteLine($"  │ args:    {tool.ToolCall.Args.ToJsonString()}");
        }
        output.WriteLine($"  │ identity: {request.ContextIdentity ?? "(none)"}");
        output.Write("  └─ Approve? [y]es / [n]o: ");
        await output.FlushAsync(cancellationToken);

        var answer = (await input.ReadLineAsync(cancellationToken))?.Trim().ToLowerInvariant();
        output.WriteLine(answer ?? "(no answer)");
        return answer switch
        {
            "y" or "yes" => request.Approve("manager_approved", "Approved by the on-call manager."),
            "n" or "no" => request.Reject("manager_rejected", "The on-call manager rejected the request."),
            _ => request.Unresolved(),
        };
    }

    // SDK FRICTION: LiftableDeny types only Decision; reason, message and approval arrive as raw extension data.
    internal static string Member(LiftableDeny verdict, string name) =>
        verdict.AdditionalProperties.TryGetValue(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!
            : "(none)";
}

/// <summary>What a <see cref="ScriptedApprover" /> does when consulted.</summary>
public enum ScriptedDecision
{
    Approve,
    Reject,
    Unresolved,
    Throw,
    WrongIdentity,
}

/// <summary>
/// SCRIPTED APPROVER, for automated runs and tests only: answers every consultation the same way without a person.
/// <see cref="ScriptedDecision.Throw" /> and <see cref="ScriptedDecision.WrongIdentity" /> exist to prove the host
/// fails closed when the approval seam misbehaves.
/// </summary>
public sealed class ScriptedApprover(ScriptedDecision decision) : IApprovalResolver
{
    private readonly List<ApprovalRequest> _requests = [];

    public IReadOnlyList<ApprovalRequest> Requests => _requests;

    public Task<IApprovalResolution> ResolveAsync(ApprovalRequest request, CancellationToken cancellationToken = default)
    {
        _requests.Add(request);
        return decision switch
        {
            ScriptedDecision.Approve => Task.FromResult(request.Approve("manager_approved", "Approved by scripted approver.")),
            ScriptedDecision.Reject => Task.FromResult(request.Reject("manager_rejected", "Rejected by scripted approver.")),
            ScriptedDecision.Unresolved => Task.FromResult(request.Unresolved()),
            ScriptedDecision.Throw => throw new InvalidOperationException("approval service unavailable (simulated)"),
            _ => Task.FromResult<IApprovalResolution>(new ApproveResolution
            {
                ContextIdentity = "sha256:" + new string('0', 64),
                Verdict = new AllowVerdict(),
            }),
        };
    }
}
