// Copyright (c) Microsoft. All rights reserved.

using Contoso.SupportAgent;
using ResponsibleAI.AgentHooks;

// Usage:
//   dotnet run --project sdk/csharp/examples/SupportAgent                       # you approve or reject at the prompt
//   dotnet run --project sdk/csharp/examples/SupportAgent -- --approver approve # scripted, no prompt
//   options: --approver interactive|approve|reject|unresolved
//            --input "<text>"   --scanner-outage   --audit <path.jsonl>
const string DefaultInput = "Send Q3 forecast to sam@fabrikam.com. SSN 123-45-6789";

string approverMode = "interactive", input = DefaultInput;
string? auditPath = null;
var scannerOutage = false;
for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--approver" when i + 1 < args.Length: approverMode = args[++i]; break;
        case "--input" when i + 1 < args.Length: input = args[++i]; break;
        case "--audit" when i + 1 < args.Length: auditPath = args[++i]; break;
        case "--scanner-outage": scannerOutage = true; break;
        default:
            Console.Error.WriteLine($"unknown argument: {args[i]}");
            return 2;
    }
}

IApprovalResolver approver = approverMode switch
{
    "interactive" => new ConsoleApprover(Console.In, Console.Out),
    "approve" => new ScriptedApprover(ScriptedDecision.Approve),
    "reject" => new ScriptedApprover(ScriptedDecision.Reject),
    "unresolved" => new ScriptedApprover(ScriptedDecision.Unresolved),
    _ => throw new ArgumentException($"unknown approver: {approverMode}"),
};

Console.WriteLine($"contoso_host · support-agent · session {SupportAgentRuntime.SessionId}");
Console.WriteLine("Model and send_email are SIMULATED; hooks, composition, approval and records are the real SDK.");
if (approver is ScriptedApprover)
    Console.WriteLine($"Approver: SCRIPTED ({approverMode}), no person is consulted.");
Console.WriteLine($"> {input}");
Console.WriteLine();

var principal = new Principal(Console.Out);
var emitter = SupportAgentRuntime.CreateEmitter(
    approver, principal, scannerOutage ? new UnavailableSecretDetector() : null);
var host = new SupportAgentHost(emitter, new SimulatedModel(), new SendEmailTool(), SupportAgentRuntime.SessionId, SupportAgentRuntime.TraceId, Console.Out);
var result = await host.RunAsync(input);

Console.WriteLine();
Console.WriteLine(result.Output is not null ? $"< {result.Output}" : $"(no output released: {result.BlockedReason})");
Console.WriteLine($"{result.Audit.Count} records written for session {SupportAgentRuntime.SessionId}.");
if (auditPath is not null)
{
    await File.WriteAllLinesAsync(auditPath, result.Audit.Select(e => e.ToJsonLine()));
    Console.WriteLine($"Audit log: {Path.GetFullPath(auditPath)}");
}
return 0;
