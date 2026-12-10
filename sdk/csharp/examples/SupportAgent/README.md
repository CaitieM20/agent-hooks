# Support agent: one session, ten interceptions (C#)

A runnable host and set of interceptors for the walkthrough in the
*agent-hooks walkthrough deck* ("One session, ten interceptions"). They are built on
the v0.8 .NET SDK (`ResponsibleAI.AgentHooks`).

The user asks a fictional support agent (`contoso_host`, session `s-42`):

> Send Q3 forecast to sam@fabrikam.com. SSN 123-45-6789

The host redacts the SSN before the model sees it. It then holds the external email until a
human approves it, sends it, and writes one interception record per hook.

## What is real and what is simulated

| Component | Status |
|---|---|
| Hook dispatch, `sequential/first_deny` composition, `on_approval: resume`, approval-identity echo checks, transform validation and records | **Real SDK** (`HookEmitter.FromDeclarationFile`) |
| Configuration: binding order, points, mode, timeouts, `on_error` | **Real**: comes from the operator file [`support-agent.hooks.json`](support-agent.hooks.json) |
| Enforcement: skip denied tools, never emit `post_tool_call` for them, pass transformed requests downstream | **Real host code** ([`SupportAgentHost.cs`](SupportAgentHost.cs)) |
| Interceptors: budget, PII redactor, email policy, secret scanner | **Real logic, demo-grade**. The PII and secret checks are simple regexes and **are not production security controls**. |
| Model (`example-model`) | **Simulated.** It is deterministic: it parses "send X to address" and asks for `send_email`. No LLM, no credentials. |
| `send_email` tool | **Simulated.** It writes to an in-memory outbox and returns `{status:"sent", message_id:"m-981"}`. No email is sent. |
| Approver `human` | **Interactive** by default (`ConsoleApprover` prompts on stdin). The `--approver approve/reject/unresolved` options and the tests use a **scripted** approver that is labelled as such. |

## Run it

From `sdk/csharp`:

```sh
dotnet run --project examples/SupportAgent                          # you approve at the prompt
dotnet run --project examples/SupportAgent -- --approver approve    # scripted approval, no prompt
dotnet run --project examples/SupportAgent -- --approver reject     # fail closed: the tool never runs
dotnet run --project examples/SupportAgent -- --approver approve --scanner-outage   # on_error: continue
dotnet run --project examples/SupportAgent -- --approver approve --audit audit.jsonl
dotnet test examples/SupportAgent.Tests
```

`--input "<text>"` replaces the prompt. Sample output with scripted approval:

```text
#0 agent_startup    allow      [budget=allow]
#1 input            transform  [budget=allow, pii=transform]
#2 pre_model_call   allow      [budget=allow]
#3 post_model_call  allow      [pii=allow]
#4 pre_tool_call    allow     resolved_by=approval  [budget=allow, email-policy=deny(email.external_recipient)]
     host: called send_email (simulated)
#5 post_tool_call   allow      [budget=allow, secret-scan=allow]
#6 pre_model_call   allow      [budget=allow]
#7 post_model_call  allow      [pii=allow]
#8 output           allow      [budget=allow, pii=allow]
#9 agent_shutdown   allow      [budget=allow]

< Done. I sent the Q3 forecast to Sam.
10 records written for session s-42.
```

## Mapping to the deck

| Seq | Point | Bindings (declaration order) | What happens |
|---|---|---|---|
| 0 | `agent_startup` | budget | allow |
| 1 | `input` | budget, pii | pii returns `transform`, replacing the whole input with SSN → `[REDACTED]`. The SDK validates and folds it, and the host forwards `result.Request`. |
| 2 | `pre_model_call` | budget | allow. The model receives the redacted message only. |
| 3 | `post_model_call` | pii | allow. The model requests `send_email` (`c1`, to `sam@fabrikam.com`). |
| 4 | `pre_tool_call` | budget, email-policy | email-policy returns a liftable deny `email.external_recipient`. The SDK consults the `human` resolver, which approves and echoes the context identity. The combined verdict is allow with `resolved_by: approval`. |
| 5 | `post_tool_call` | budget, secret-scan | allow. The result is `{status:"sent", message_id:"m-981"}`. |
| 6 | `pre_model_call` | budget | allow. The conversation now includes the tool message for `c1`. |
| 7 | `post_model_call` | pii | allow: "Done. I sent the Q3 forecast to Sam." (`finish_reason: stop`). |
| 8 | `output` | budget, pii | allow |
| 9 | `agent_shutdown` | budget | allow. Summary: completed, 1 tool call, 0 errors. |

`secret-scan` declares `on_error: continue`; every other binding inherits `on_error: deny`.

The tests in [`SupportAgent.Tests`](../SupportAgent.Tests) cover the following:

- **Happy path.** Ten records in sequence 0–9, one transform, and one approval that happens
  before the email is sent. The model never sees the SSN.
- **Records.** Records do not contain the SSN, the address, the body or the tool result.
- **Fail closed.** Rejection, `unresolved`, a resolver that throws, and an identity mismatch each
  produce 9 records. The tool never runs and no `post_tool_call` is emitted.
- **Scanner outage.** The scanner failure becomes a recorded allow with
  `substituted_for: host_error:interceptor_failed` and `host_warning:control_failed`, and the
  principal is notified.
- **Secret in a tool result.** The result is withheld from the model.
- **Missing notifier.** The declaration refuses `on_error: continue` when no notifier is
  registered.

## Differences from the deck (v0.8 is authoritative)

- **No `sequence` or `session` in contexts or records.** v0.8 removed them (CHANGELOG, P-270),
  and spec §4.1 forbids putting identity claims in `metadata`. The host wraps each SDK record in
  its own envelope, `{session_id, sequence, record}` (`AuditEntry`), and correlates on the wire
  with a W3C `trace` (one trace id per session, one span per interception).
- **Record #4 shows `decided_by: null` and no approval reason.** The deck shows
  `decided_by: 1` and `reason: manager_approved`. See SDK finding 1.
- **The deck's draft API names are not used.** This sample uses the v0.8 SDK surface:
  `I*Hook` interfaces, `*HookResponse` factories, `IApprovalResolver`, `HostRegistry` and
  declaration files.

## SDK findings

These are SDK or spec issues, not choices made by this sample, unless a finding says otherwise.

1. **Under `on_approval: resume`, the record loses `decided_by` and the approver's reason.**
   - Spec §7.6 says `decided_by` "remains the index of the interceptor whose liftable deny was
     consulted".
   - `HookEmitter.Dispatch.cs` `FirstDenyAsync` ends a resumed fold with
     `(Verdicts.Allow(), null)` when no transform followed. As a result, the pre_tool record has
     `decided_by: null`, and `"manager_approved"` appears nowhere in the record.
   - Repro: `--approver approve --audit a.jsonl`, then inspect sequence 4.
   - The TypeScript emitter (`emitter.ts` ~L1226) behaves the same way. CTK vectors 080/105 don't
     assert `decided_by`.
   - §10.3 reserves `null` for "pure-allow combinations", so this needs a spec ruling, not a
     unilateral SDK patch.
   - The tests deliberately do not assert this value.
2. **Approval requests are weakly typed.**
   - `ApprovalRequest.Verdict` is `LiftableDeny`, which exposes only `Decision`. The reason,
     message and `approval` hints sit in `AdditionalProperties` as `JsonElement`s.
   - A resolver UI has to dig them out by hand (see `ConsoleApprover.Member`).
3. **Tool-call conversations are untyped.**
   - `ModelMessage` has only `Role` and `Content`. `tool_call_id` and assistant `tool_calls` go
     through `AdditionalProperties`, which is the only way to model the deck's seq 6.
4. **Builder and declaration paths treat a missing notifier differently.**
   - With the builder, `OnError.Continue` without `OnControlFailure` silently stays fail-closed.
     This is documented in `HookEmitterBuilder.cs` ~L256.
   - With a declaration, the same setup is refused at load time with
     `declaration_error:surface_unsupported` ("on_error: continue requires a control failure
     notifier").
   - Hosts that switch between the two paths get different outcomes. The notifier must be
     registered on the `HostRegistry` before `FromDeclarationFile`.
5. **There is no common request interface.**
   - Every request type redeclares `Timestamp` and `Trace`, so a generic emit helper cannot set
     them. The host uses a factory lambda per call site instead.
6. **Records carry no host correlation.**
   - The record sink receives the `InterceptionRecord` without any host-supplied key, so a sink
     cannot attribute records to a session.
   - The host uses `EmitResult.Record` and its own envelope instead of `WithRecordSink`.
7. **Transforms are verbose.**
   - Producing a transform means rebuilding the full member. The redactor walks
     `JsonElement` → `JsonNode` → `JsonElement` to rewrite string leaves. That works, but there is
     no helper.

Sample choices, not SDK limits:

- The model and the tool are simulated.
- PII and secret detection use demo regexes.
- `max_model_calls`/`max_tool_calls` are counted per emitter instance (one session).
- Denied tools are reported to the model as a tool error message, which is how the host tells
  the model the tool was blocked.
