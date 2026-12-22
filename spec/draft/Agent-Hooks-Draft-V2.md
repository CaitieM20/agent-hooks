<a id="draft-v2"></a>

# Agent Hooks Specification - Draft V2

This is a proposed reorganization of the [current draft](AGENT-HOOKS-DRAFT.md), not a new wire version.

> **Draft:** This is the working text for the next specification version.
> It is not a released specification. The latest released version is
> [0.8](../0.8/AGENT-HOOKS-0.8.md). The draft is the version `draft`,
> wire string `agent-hooks/draft`. It changes without notice and is never
> claimed. A cut copies it to a numbered version and the numbered copy
> gets its own wire string.

> **Status:** Draft · **Version:** `DRAFT` · **Date:** 2026-12-10
> **Editors:** Responsible AI / Agent Governance Toolkit
>
> This document defines a framework-neutral contract for **lifecycle hooks** in
> AI agent systems: a fixed set of interception points, the context payload a host
> framework supplies at each point, the verdict an interceptor returns, and
> the obligations a host MUST honour for each verdict. It is extracted from and
> supersedes §4, §13, §14, §17, and §18 of the Agent Control Specification
> v0.3.1-beta, which becomes one conformant interceptor of this contract.

The generated [schema reference](REFERENCE.md) documents the TypeSpec
declarations and their properties. The JSON Schemas remain the normative validation artifacts.

<a id="v2-contents"></a>

## Contents

- [Overview](#v2-overview)
- [Shared protocol types](#v2-shared-protocol-types)
- [Interception points](#v2-interception-points)
- [Host and interceptor behavior](#v2-host-and-interceptor-behavior)
- [Conformance](#v2-conformance)
- [Security considerations](#v2-security-considerations)
- [References](#v2-references)

<a id="v2-overview"></a>

## Overview

<a id="v2-scope"></a>

### Scope

[Pure Specification]

This specification defines the bidirectional control contract between a
**host** (an agent framework or runtime that executes an agent loop) and an
**interceptor** (a component that controls the agent at well-defined
lifecycle points by returning a verdict the host MUST act on). It defines:

- the closed set of **interception points** at which a host MUST invoke registered
  interceptors,
- the [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) JSON payload a host
  MUST construct at each interception point. Each interception point has a corresponding request shape.
- the [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) JSON payload an
  interceptor MUST return. Each interception point has a corresponding response shape.
- the **obligations** a host MUST honour for each verdict decision,
- the closed set of **composition profiles** by which a host combines the
  verdicts of multiple interceptors ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)),
- a capability-scoped **conformance** model and a language-agnostic
  **Conformance Test Kit** (CTK).

This specification does NOT define how an interceptor computes a verdict.
Policy languages, manifests, dispatchers, annotators, and information-flow
lattices are out of scope and are defined by interceptor specifications such
as the Agent Control Specification (ACS).

This specification is a control plane, not a telemetry plane. It does NOT
define a passive observation, tracing, or metrics interface.

Every registered interceptor MUST compute a `Verdict` and return it as part of
the [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse). An interceptor that
has no control decision to make returns
`{"verdict":{"decision":"allow"}}`.

<a id="v2-key-words"></a>

### Key words

The key words MUST, MUST NOT, REQUIRED, SHALL, SHALL NOT, SHOULD, SHOULD NOT,
RECOMMENDED, MAY, and OPTIONAL in this document are to be interpreted as
described in [RFC 2119] and [RFC 8174] when, and only when, they appear in all
capitals.

<a id="v2-design-invariants"></a>

### Design invariants

[Pure Specification]

- **Determinism.** Given the same [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest)
  and the same interceptor state, an interceptor SHOULD return the same
  [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse). A host MUST NOT depend on
  non-determinism for correctness.
- **Fail closed.** A host that cannot construct a valid
  [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest), cannot reach a registered
  interceptor, or receives an invalid [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) MUST treat the
  outcome as `deny` with a `host_error:*` reason per [Reserved reasons](#v2-reserved-reasons). The one opening is
  the per-binding failure posture of [Failure handling](#v2-failure-handling): an administrator can set a
  binding's `on_error` to `continue`, and only for the three interceptor
  failures named there. The default is `deny` everywhere, the failure is
  still recorded with its `host_error:*` reason, and the principal is told.
- **No silent bypass.** A host MUST NOT execute the action guarded by an
  interception point without first invoking every interceptor its declared
  composition profile ([Composition profiles](#v2-composition-profiles)) requires for that point and honouring the
  combined verdict per [Host obligations](#v2-host-obligations).
- **Fail closed by construction.** An escalation is not a distinct decision
  waiting on the host to remember not to proceed: it is a `deny` carrying an
  `approval` block ([Verdict](#v2-verdict)). Unless the approval seam ([Approval seam](#v2-approval-seam)) lifts it, nothing
  proceeds — there is no unresolved intermediate state.

<a id="v2-trust-model-and-non-goals"></a>

### Trust model and non-goals

[Pure Specification]

This specification constrains a **cooperating host**. It is not a
security boundary against a hostile or buggy host, and conformance is
not a security certification.

- The host is inside the trust boundary. Every obligation in [Host obligations](#v2-host-obligations) and
  [Design invariants](#v2-design-invariants) is a MUST on the host; a host that does not honour them voids
  the contract. This specification defines no mechanism to detect a
  host that skips interception points, ignores verdicts, or
  misreports enforcement mode.
- Registered interceptors are inside the host process and are fully
  trusted by the host. They receive the [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) payload (which may
  contain user PII, secrets in tool arguments, and model output) and
  any registered interceptor MAY return `deny` at any interception point, or
  `transform` at the six points permitted by [Interception points](#v2-interception-points). Registering an interceptor is equivalent to
  granting it write access to every action the agent takes.
- The approval resolver ([Approval seam](#v2-approval-seam)) is inside the host process and is fully
  trusted by the host.
- The eight interception points in [Interception points](#v2-interception-points) are the paths a conformant host
  wires. This specification does not claim complete mediation: a
  framework MAY expose code paths (direct tool execution, plugin
  hooks, background tasks) that do not reach any interception point,
  and the CTK cannot detect them.
- This specification does not define sandboxing, process isolation,
  authentication of interceptors, or authorization of who may register
  an interceptor. Those are host concerns.
- Conformance ([Conformance](#v2-conformance)) attests that the host adapter honours the verdict
  contract under CTK conditions with a mocked model and tools. It is
  not adversarial testing and MUST NOT be presented as a security
  certification.

<a id="v2-terminology"></a>

### Terminology

| Term | Definition |
| --- | --- |
| **Host** | An agent framework, SDK, or runtime that executes an agent loop and dispatches to interceptors at each interception point. |
| **Interceptor** | A component registered with the host that receives a [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) and returns its matching [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse). |
| **Interception point** | One of the eight named lifecycle positions in [Interception points](#v2-interception-points), defined by the [`InterceptionPoint` enum](REFERENCE.md#agenthooks-interceptionpoint). |
| [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) | The JSON payload the host constructs at an interception point per [HooksRequest](#v2-hooksrequest). |
| [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) | The JSON object an interceptor returns per [HooksResponse](#v2-hooksresponse), containing required `verdict` and optional `extensions`. |
| **Verdict** | The decision content of a [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse): `allow`, `deny`, or (where permitted) `transform`, with its decision metadata. See the [verdict types](REFERENCE.md#reference-verdicts). |
| **Action** | The host operation immediately following a `pre_*` interception point or immediately preceding a `post_*` interception point (a model call, a tool invocation, emitting output). |
| **Permit verdict** | A verdict whose `decision` is `allow` or `transform`. |
| **Block verdict** | A verdict whose `decision` is `deny` (with or without an `approval` block). |
| **Liftable deny** | A `deny` verdict carrying an `approval` block ([Verdict](#v2-verdict)): denied as-is, unless the approval seam resolves to a permit. |
| **Composition profile** | The host-declared rule set ([Composition profiles](#v2-composition-profiles)) for how the verdicts of multiple interceptors combine into one combined verdict at one emission. |
| **Combined verdict** | The single verdict that results from composing all interceptor verdicts (and any approval resolution) at one emission; the verdict [Host obligations](#v2-host-obligations) obligations apply to. |
| **Severity** | The total order on verdicts used by aggregation ([Aggregation](#v2-aggregation)): `deny` > liftable deny > `transform` > `allow`. |
| **Identity provider** | The host-declared function that maps a [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) to its `context_identity` string ([Identity provider](#v2-identity-provider)). |
| **Emission** | One invocation of the interception machinery at one interception point: context construction, interceptor dispatch per the profile, and record production. |
| **CTK** | The Conformance Test Kit defined in [Conformance](#v2-conformance) and shipped under `conformance/`. |

<a id="v2-shared-protocol-types"></a>

## Shared protocol types

<a id="v2-hooksrequest"></a>

### HooksRequest

[Pure Specification]

See the generated [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) envelope
and [hook request schemas](REFERENCE.md#reference-hook-requests) for the wire shapes.

<a id="v2-required-core"></a>

#### Required core

[`ContextMetadata`](REFERENCE.md#agenthooks-contextmetadata) defines the
required and optional metadata fields shared by every
[`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest).

The host validates each request against the specification version it names.
A host SHOULD populate the optional [trace metadata](REFERENCE.md#agenthooks-trace)
when the underlying framework exposes it; its absence is conformant.

Context metadata carries no identity. Agent, tenant, caller, and user
identity, roles, and authorization claims are established by verified
authentication outside the hook context ([Trust model and non-goals](#v2-trust-model-and-non-goals), [Interceptor contract and composition](#v2-interceptor-contract-and-composition)), not by
request-supplied fields. `trace` MUST NOT be treated as authentication or
authorization evidence, and a host MUST NOT place authentication tokens or copied
identity claims in context metadata or `extensions`.

<a id="v2-hook-request-fields"></a>

#### Hook request fields

The [hook request reference](REFERENCE.md#reference-hook-requests) defines the
required fields by point. The host SHOULD populate optional fields when the
underlying framework exposes the data; their absence is conformant.

For the request types and examples, see the individual [interception points](#v2-interception-points).

<a id="v2-value-domain"></a>

#### Value domain

[Pure Specification]

Contexts cross language boundaries as JSON. Hosts:

- MUST NOT place non-finite floating-point values (NaN, ±Infinity) or
  lone Unicode surrogates in any context field. These are not
  representable in interoperable JSON ([RFC 7493]); SDK marshalling
  layers reject them fail-closed (`host_error:context_invalid`) rather
  than letting per-language encoders corrupt them silently.
- SHOULD encode integer identifiers that may exceed ±(2⁵³−1) — 64-bit
  database keys, snowflake IDs — as decimal **strings** at the adapter
  boundary (the proto3 JSON convention). Rationale: a JavaScript
  interceptor observes such integers already rounded by `JSON.parse`,
  so the value evaluated can differ from the value the tool executes;
  and the default identity provider ([Identity provider](#v2-identity-provider)) rejects them.

Neither the core nor any SDK normalizes values. A value is either
accepted as supplied or rejected with an actionable message; nothing is
silently rewritten.

<a id="v2-request-extensions"></a>

#### Request extensions

See [`Extensions`](REFERENCE.md#agenthooks-extensions) for the namespace key
grammar. The namespaces `acs`, `ctk`, and
`agent_hooks` are reserved by this specification. A host MUST pass `extensions`
through to interceptors verbatim and MUST NOT interpret namespaces it does not
own.
The same namespace grammar and reservations apply to response `extensions`
([Response Extensions](#v2-response-extensions)). These are separate request and response metadata objects, not verdict
fields. The schema encodes the namespace grammar; namespace ownership and
reservations remain semantic requirements even where schema validation alone
does not enforce them.

<a id="v2-unknown-members-and-unknown-values"></a>

#### Unknown members and unknown values

[Pure Specification]

Every object this specification defines is **open**, and every value set it
defines is **open** except the three members that select a variant (below). A sender that implements a later revision may add members
and values; a receiver that implements an earlier one keeps working. This is the
same forward-compatibility model as MCP and most JSON wire protocols. It is a
deliberate choice over closed shapes; see P-333 for the alternatives considered.

**Unknown members.** A receiver — host, interceptor, approval resolver,
declaration loader, record consumer or SDK — MUST ignore an object member this
specification version does not define. Ignoring a member means it has no
effect: it is not an error, it does not change the meaning of any known member,
and it never acquires control semantics, however it is named or nested. An
unknown `scope`, `conditions`, `policy` or `mode` member inside a verdict is
ignored exactly like an unknown `trace` member. Ignoring is the whole receiving
requirement; an SDK need not otherwise round-trip unknown members losslessly.
The one exception is a transform replacement, which an interceptor SDK MUST
re-serialize with its unknown members intact (below).

**Unknown values.** Where a member's value set is listed by this specification
(a mode, a profile, a capability, a reason code, a role), a receiver MUST accept a string outside the list without
rejecting the document, and MUST give it the fail-safe meaning in the table
below. A value that controls what the host does never falls back to a more
permissive behaviour. Senders MUST still emit only the values defined by the
version they speak: a host MUST NOT emit an undefined `interception_point`
([Interception points](#v2-interception-points)), decision, reason or record value.

| Location of the unknown value | Fail-safe meaning |
| --- | --- |
| `failure.on_error` or a binding's `on_error` ([Failure posture: on_error](#v2-failure-posture-on-error), [Bindings](#v2-bindings)) | `deny`. |
| `mode` ([Enforcement mode](#v2-enforcement-mode)) | `enforce`. |
| `on_disagreement`, `on_transform_conflict` ([Composition profiles](#v2-composition-profiles)) | `deny`. |
| `composition.profile`, `composition.on_approval` ([Composition profiles](#v2-composition-profiles)), `posture.tool_seam_host_error`, a `surface` interception point or capability, a value in a defined profile's knob support list under `surface.profiles`, a binding's `at` ([Host declaration document](#v2-host-declaration-document)) | No fallback exists; the loader refuses the document as `declaration_error:surface_unsupported` ([Loading and refusal](#v2-loading-and-refusal)). |
| A `surface.profiles` key that is not a defined profile | Not a value: it is an unknown member, so it is ignored, never consulted, and dropped from the resolved declaration ([Members and defaults](#v2-members-and-defaults)). Its support lists are not checked. |
| Descriptive values: message `role`, `input.role`, `summary.reason`, `response.finish_reason`, record members such as `resolved_by`, `substituted_for` or a [Reserved reasons](#v2-reserved-reasons) reason the reader does not know | Ignored or displayed verbatim; no control effect. |

**Variant-selecting members.** `verdict.decision` ([Verdict](#v2-verdict)), approval resolution
`outcome` ([Approval seam](#v2-approval-seam)) and request `interception_point` ([Interception points](#v2-interception-points)) each select which shape the
rest of the object takes. Their value sets are closed: the schemas define no
catch-all variant, and a document carrying an undefined value fails validation.
The members of each variant are still open. An undefined `decision` or
`outcome` is not a compatibility break, because it already has a fail-safe
outcome; an undefined `interception_point` is handled by dispatch, not by a
fail-safe outcome:

| Undefined selector value | Result |
| --- | --- |
| `verdict.decision` in an interceptor response ([Verdict](#v2-verdict)) | The verdict is invalid: `deny` with `host_error:verdict_invalid` ([Failure handling](#v2-failure-handling)); the registration's `on_error` ([Failure posture: on_error](#v2-failure-posture-on-error)) applies as to any invalid verdict. |
| `verdict.decision` in an approval resolution's verdict ([Approval seam](#v2-approval-seam)) | The resolution is invalid: `deny` with `host_error:verdict_invalid` ([Approval seam](#v2-approval-seam) resolution validation step 3); `on_error` does not apply to approval seam failures ([Failure posture: on_error](#v2-failure-posture-on-error)), so the deny stands. |
| Approval resolution `outcome` ([Approval seam](#v2-approval-seam)) | The resolution is invalid: a failed consultation, `host_error:approval_resolver_failed`; the deny stands. |
| Request `interception_point` | A binding limits dispatch only when its effective `at` set is limited. An omitted `at` defaults to every point on the host's declared surface ([Bindings](#v2-bindings)), so an older interceptor may receive a newly added point. |

A later revision adds a decision, outcome or point as a new variant. That is
schema-additive, but it does not by itself ensure compatibility: support for a
new point must be established before the host dispatches it, for example by
limiting an older interceptor's binding `at` to points it supports, or by a
separately specified capability negotiation mechanism. An explicit `at` list
helps only when it is configured from points the interceptor is known to
support; the list itself does not prove support.

**Transforms.** A `transform` replaces a whole member ([Transform Verdict](#v2-transform-verdict)). Interceptor
SDKs MUST preserve unknown members when they re-serialize a transform's
replacement value, so that an interceptor built on an older SDK does not strip
members added by a newer host. A member absent from the replacement is
**removed**: the host MUST NOT restore it from the original, whether or not the
host knows it. Members outside the replaced target are unchanged.

**Version boundary (interim).** Interceptors MUST NOT rely on members or values
that are not defined in the specification version the host advertises in the
request's `spec`. A newer field an older host ignores — for example a narrowing
condition on an `allow` — has no effect, so an interceptor that needs it must
not run against that host. Until config-time version and capability negotiation
exists (P-333, Future work), this is the operator's responsibility.

**What openness does not change.**

- Known members keep every type, pattern, range and required-member
  constraint; an unknown member never stands in for a missing required one.
- [Value domain](#v2-value-domain)'s interoperable value domain and the prohibition on duplicate member
  names apply at every depth, unknown members included.
- Unknown request members are outside the [Identity provider](#v2-identity-provider) context identity only
  where the [The jcs-sha256 provider](#v2-the-jcs-sha256-provider) projection selects members: at the payload root and
  inside the projected subfield whitelists (e.g. `tool_call.{id,name,args}`).
  A projected member included whole — such as `messages` or
  `tool_call.args` — is hashed with any unknown members nested inside it.
- Unknown members never enter the payload-free interception record beyond its
  [The interception record](#v2-the-interception-record) projection, nor the resolved host declaration ([Members and defaults](#v2-members-and-defaults)).
- `extensions` ([Request extensions](#v2-request-extensions), [Response Extensions](#v2-response-extensions)) keeps its namespace grammar, reservations and
  ownership rules; it remains the place for metadata a sender wants carried.
- Declaration sealing ([Equivalence and sealing](#v2-equivalence-and-sealing)) — no mutation after emitter construction — is
  unrelated to JSON openness and is unchanged.

<a id="v2-hooksresponse"></a>

### HooksResponse

[Pure Specification]

An interceptor MUST return a [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse)
conforming to the [response schema for the request's interception point](REFERENCE.md#reference-hook-responses).
A receiver ignores unknown root members ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)). The nested verdict follows [Verdict](#v2-verdict)
and the hook-specific constraints in [Hook response shapes](#v2-hook-response-shapes); response metadata follows [Response Extensions](#v2-response-extensions).

<a id="v2-hook-response-shapes"></a>

#### Hook response shapes

See [Interception points](#v2-interception-points) for the transform target at each interception point.

For the response types and examples, see the individual [interception points](#v2-interception-points).

<a id="v2-evidence"></a>

#### Evidence

`evidence` is an opaque pointer to an offline-verifiable artefact supporting
the verdict. A host MUST NOT dereference `verification_pointers`. A host MUST
propagate `evidence` to its audit sink unchanged when present.

The size cap is measured as the UTF-8 byte length of the RFC 8785
canonical JSON serialization ([The jcs-sha256 provider](#v2-the-jcs-sha256-provider)) of the `evidence` member. A
verdict whose `evidence` exceeds 10240 bytes fails [HooksResponse](#v2-hooksresponse) validation: the
host MUST treat the whole verdict as
`{"decision": "deny", "reason": "host_error:verdict_invalid"}`. The
bound keeps the interception record ([The interception record](#v2-the-interception-record)), which carries `evidence`
through, itself bounded.

<a id="v2-result-labels"></a>

#### Result labels

`result_labels` is the interceptor's return channel for label-flow tracking. A
host MUST persist `result_labels` alongside the data the interception point's payload
produced (a tool result, a model output, a final output) and SHOULD resurface
them as `extensions.<interceptor-namespace>.source_labels` on later hooks whose
payload derives from that data. A host MUST NOT persist `result_labels` for an
action that did not proceed (a `deny` that was not lifted).

<a id="v2-response-extensions"></a>

#### Response Extensions

[`Extensions`](REFERENCE.md#agenthooks-extensions) ·
[Example](schema/examples/AgentStartupHookResponse/allow-with-extensions.json)

The namespaces `acs`, `ctk`, and `agent_hooks` are reserved and MUST NOT
be used for provider-specific data ([Request extensions](#v2-request-extensions)). Values are opaque provider-defined
data and MUST satisfy the I-JSON value domain ([Value domain](#v2-value-domain)). Integer literals outside
±(2^53−1), non-finite numbers, and lone Unicode surrogates MUST be rejected,
not rounded, normalized, or silently rewritten. Larger integers MUST be
encoded as strings.

When a response is received as JSON text, a duplicate member at any object
level in that response MUST be rejected, including in `extensions` values.
A parser that has already collapsed duplicate members cannot detect this
condition; rejection MUST occur before that information is lost.

The UTF-8 byte length of the RFC 8785 canonical serialization of the complete
`extensions` object MUST NOT exceed 65,536 bytes, including namespace keys and
all values across providers. An absent `extensions` member contributes zero
bytes; an explicitly present empty object contributes two. This bound is
independent of the 10,240-byte `evidence` limit in [Evidence](#v2-evidence). JSON Schema cannot
express the canonical-byte limit. SDKs MUST enforce it and serialize accepted
extension data as I-JSON; they do not preserve transport bytes or number
spellings.

Response extensions are metadata only. They MUST NOT affect enforcement,
verdict composition, or approval resolution; a host MUST NOT merge them into
the combined verdict or copy them into an interception record ([The interception record](#v2-the-interception-record)). A
response that violates this section fails the response gate as
`deny host_error:verdict_invalid` ([Failure handling](#v2-failure-handling)).

<a id="v2-verdict"></a>

### Verdict

[Pure Specification]

Every [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) contains a `verdict` object whose `decision` defines
whether the action is allowed to proceed. The `decision` MUST be one of
`allow`, `deny`, or `transform`, subject to [Hook response shapes](#v2-hook-response-shapes); any other decision is
treated as `deny` with `host_error:verdict_invalid` ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)). Only members defined
by the [verdict type for its decision](REFERENCE.md#reference-verdicts) have meaning; a host ignores any other member,
including a member another decision defines (a `transform` on an `allow` is
ignored, never applied).

<a id="v2-decision-semantics"></a>

#### Decision semantics

| Decision | Class | Semantics |
| --- | --- | --- |
| `allow` | permit | The action proceeds with the hook payload unchanged. |
| `transform` | permit | The action proceeds with the hook's transformable member replaced per [Transform Verdict](#v2-transform-verdict) |
| `deny` | block | The action MUST NOT proceed. |
| `deny` + `approval` | block (liftable) | The action MUST NOT proceed **unless** the approval seam ([Approval seam](#v2-approval-seam)), consulted per the composition profile ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)), resolves to a permit verdict. A host with no registered resolver enforces the deny as-is; that is conformant behaviour, not an error. |

**Warnings.** A warning is a recorded concern that does not affect
control flow. A host MUST record `warnings` on the interception record
([The interception record](#v2-the-interception-record)) and SHOULD surface them to its own logging. There is no
separate `warn` decision: what earlier drafts expressed as `warn` is
`allow` with a `warnings` entry. SDKs provide `Verdict.warn(...)` as
constructor sugar for exactly that shape.

**Escalation.** There is no separate `escalate` decision: an
escalation is a `deny` with an `approval` block — denied as-is, unless
approved. This makes fail-closed a property of the type: an unconsumed
or unresolved escalation *is* a deny, with no host obligation needed to
keep it from proceeding. SDKs provide `Verdict.escalate(...)` as
constructor sugar for a deny with an empty `approval` block.

**Severity.** Aggregation ([Aggregation](#v2-aggregation)) uses this total order, fixed by this
specification and not host-configurable:

```
deny  >  deny+approval  >  transform  >  allow
```

A plain deny dominates a liftable one: if any interceptor
unconditionally denies, consulting an approver is pointless.

A host that receives a verdict that is not a JSON object, whose `decision` is
absent or invalid, whose `reason` starts with `host_error:`, whose `transform`
or `approval` presence violates its verdict schema, whose `warnings` is not
an array of objects, whose `warnings[].reason` starts with `host_warning:`,
whose `evidence` is not an object, or whose
`result_labels` is not an array of strings MUST treat it as
`{"decision": "deny", "reason": "host_error:verdict_invalid"}`.

<a id="v2-verdict-types"></a>

#### Verdict types

<a id="v2-verdict-base"></a>

##### Verdict Base

[`VerdictBase`](REFERENCE.md#agenthooks-verdictbase) documents the common
members. The permitted decision is determined by the hook response ([Hook response shapes](#v2-hook-response-shapes)).

<a id="v2-allow-verdict-data"></a>

##### Allow Verdict Data

[`AllowVerdict`](REFERENCE.md#agenthooks-allowverdict) ·
[Example](schema/examples/Verdict/allow-with-warning.json)

<a id="v2-deny-verdict"></a>

##### Deny Verdict

[`DenyVerdict`](REFERENCE.md#agenthooks-denyverdict) ·
[Example](schema/examples/Verdict/deny-with-approval.json)

<a id="v2-transform-verdict"></a>

##### Transform Verdict

[`TransformVerdict`](REFERENCE.md#agenthooks-transformverdict) takes the
replacement type for the hook ([Hook response shapes](#v2-hook-response-shapes)). The target is listed in [Interception points](#v2-interception-points). A transform
MUST NOT be returned at `agent_startup` or `agent_shutdown`.

- A host MUST replace the entire indicated member atomically. It MUST NOT merge
  objects, append messages, interpret paths, or treat omitted nested properties
  as instructions to preserve existing values.
  An interceptor returning a complete replacement is responsible for carrying
  forward members it intends to retain within that member; interceptor SDKs
  MUST preserve unknown members when re-serializing it ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)). A member the
  replacement omits is removed: the host MUST NOT restore it from the original,
  known or unknown. Members outside the replaced target remain unchanged.
- Before applying a transform, the host MUST construct a candidate request
  using the complete replacement and validate that candidate against the strict
  request shape for its `interception_point` defined in [Required core](#v2-required-core)–[Hook request fields](#v2-hook-request-fields). The host MUST commit the
  candidate only after validation succeeds; it MUST leave the original request
  unchanged if validation fails. A response that passes its response schema
  but whose replacement makes the candidate request invalid fails with
  `host_error:transform_invalid` ([Reserved reasons](#v2-reserved-reasons)), not `host_error:verdict_invalid`.
- Shape/type failures at the response gate yield `host_error:verdict_invalid`
  per [Failure handling](#v2-failure-handling).

<a id="v2-interception-points"></a>

## Interception points

[Pure Specification]

A host MUST emit the following eight interception points. The set is closed;
a host MUST NOT emit a [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest)
whose `interception_point` is not one of
these values.

- [`agent_startup`](#hook-agent_startup)
- [`input`](#hook-input)
- [`pre_model_call`](#hook-pre_model_call)
- [`post_model_call`](#hook-post_model_call)
- [`pre_tool_call`](#hook-pre_tool_call)
- [`post_tool_call`](#hook-post_tool_call)
- [`output`](#hook-output)
- [`agent_shutdown`](#hook-agent_shutdown)

<a id="v2-ordering"></a>

### Ordering

[Pure Specification]

Within a single session a host MUST emit interception points such that:

1. `agent_startup` precedes every other interception point.
2. `agent_shutdown` follows every other interception point.
3. Each `input` precedes the `pre_model_call`, `pre_tool_call`, and `output`
   hooks that result from it.
4. Each `pre_model_call` is followed by exactly one corresponding
   `post_model_call` unless the model call is blocked per [Host obligations](#v2-host-obligations).
   `request_id` ([Hook request fields](#v2-hook-request-fields)), when present, is the pairing key; a host that
   emits concurrent model calls SHOULD populate it.
5. Each `pre_tool_call` is followed by exactly one `post_tool_call` for the
   same `tool_call.id` unless the tool call is blocked per [Host obligations](#v2-host-obligations).

A host that supports multi-turn sessions MAY emit multiple
`input` → … → `output` cycles between a single `agent_startup` and
`agent_shutdown`.

<a id="v2-capability-subsetting"></a>

### Capability subsetting

[Default Implementation]

A host that does not perform model calls (e.g., a pure tool router) MAY omit
`pre_model_call` and `post_model_call`. A host that does not invoke tools MAY
omit `pre_tool_call` and `post_tool_call`. Such a host MUST declare its omitted
capabilities to the CTK per [CTK](#v2-ctk) and MUST still emit `agent_startup`, `input`,
`output`, and `agent_shutdown`.

<a id="hook-agent_startup"></a>

### `agent_startup`

[Pure Specification]

<a id="agent_startup-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `agent_startup` | Once, before the first `input` of a session. | none | no |

<a id="agent_startup-request"></a>

#### Request

[`AgentStartupRequest`](REFERENCE.md#agenthooks-agentstartuprequest) ·
[Example](schema/examples/AgentContext/agent-startup.json)

<a id="agent_startup-response"></a>

#### Response

[`AgentStartupHookResponse`](REFERENCE.md#agenthooks-agentstartuphookresponse) ·
[Example](schema/examples/AgentStartupHookResponse/allow.json)

<a id="agent_startup-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [session boundaries](#v2-session-boundaries), and [host obligations](#v2-host-obligations).

<a id="hook-input"></a>

### `input`

[Pure Specification]

<a id="input-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `input` | On ingress of each external request into the session. | `input` | yes |

<a id="input-request"></a>

#### Request

[`InputRequest`](REFERENCE.md#agenthooks-inputrequest) ·
[Example](schema/examples/AgentContext/input.json)

<a id="input-response"></a>

#### Response

[`InputHookResponse`](REFERENCE.md#agenthooks-inputhookresponse) ·
[Example](schema/examples/InputHookResponse/transform.json)

<a id="input-behavior"></a>

#### Behavior

See [ordering](#v2-ordering) and [host obligations](#v2-host-obligations).

<a id="hook-pre_model_call"></a>

### `pre_model_call`

[Pure Specification]

<a id="pre_model_call-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `pre_model_call` | Immediately before each model request is dispatched. | `messages` | yes |

<a id="pre_model_call-request"></a>

#### Request

[`PreModelCallRequest`](REFERENCE.md#agenthooks-premodelcallrequest) ·
[Example](schema/examples/AgentContext/pre-model-call-with-tools.json)

<a id="pre_model_call-response"></a>

#### Response

[`PreModelHookResponse`](REFERENCE.md#agenthooks-premodelhookresponse) ·
[Example](schema/examples/PreModelHookResponse/transform.json)

<a id="pre_model_call-behavior"></a>

#### Behavior

See [ordering](#v2-ordering) and [host obligations](#v2-host-obligations).

<a id="hook-post_model_call"></a>

### `post_model_call`

[Pure Specification]

<a id="post_model_call-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `post_model_call` | Immediately after each model response is received. | `response` | yes |

<a id="post_model_call-request"></a>

#### Request

[`PostModelCallRequest`](REFERENCE.md#agenthooks-postmodelcallrequest) ·
[Example](schema/examples/AgentContext/post-model-call-with-usage.json)

Each model-requested tool call MAY carry an `id`; it is not required in the
model response. The subsequent tool hooks require nonempty `tool_call.id` and
`tool_call.name`; the host MUST construct those before dispatch.

<a id="post_model_call-response"></a>

#### Response

[`PostModelHookResponse`](REFERENCE.md#agenthooks-postmodelhookresponse) ·
[Example](schema/examples/PostModelHookResponse/transform.json)

<a id="post_model_call-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [streaming model responses](#v2-streaming-model-responses), and [host obligations](#v2-host-obligations).

<a id="hook-pre_tool_call"></a>

### `pre_tool_call`

[Pure Specification]

<a id="pre_tool_call-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `pre_tool_call` | Immediately before each tool invocation. | `tool_call.args` | yes |

<a id="pre_tool_call-request"></a>

#### Request

[`PreToolCallRequest`](REFERENCE.md#agenthooks-pretoolcallrequest) ·
[Example](schema/examples/AgentContext/pre-tool-call.json)

<a id="pre_tool_call-response"></a>

#### Response

[`PreToolHookResponse`](REFERENCE.md#agenthooks-pretoolhookresponse) ·
[Example](schema/examples/PreToolHookResponse/transform.json)

<a id="pre_tool_call-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [parallel tool calls](#v2-parallel-tool-calls), and [host obligations](#v2-host-obligations).

<a id="hook-post_tool_call"></a>

### `post_tool_call`

[Pure Specification]

<a id="post_tool_call-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `post_tool_call` | Immediately after each tool invocation completes (success or error). | `tool_result.value` | yes |

<a id="post_tool_call-request"></a>

#### Request

[`PostToolCallRequest`](REFERENCE.md#agenthooks-posttoolcallrequest) ·
[Example](schema/examples/AgentContext/post-tool-call-error.json)

`tool_call.args` at `post_tool_call` MUST reflect the arguments actually passed
to the tool, i.e., the post-`transform` value when a `transform` verdict was
applied at `pre_tool_call`.

<a id="post_tool_call-response"></a>

#### Response

[`PostToolHookResponse`](REFERENCE.md#agenthooks-posttoolhookresponse) ·
[Example](schema/examples/PostToolHookResponse/transform.json)

<a id="post_tool_call-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [post-action blocking](#v2-post-action-block-semantics), [parallel tool calls](#v2-parallel-tool-calls), and [host obligations](#v2-host-obligations).

<a id="hook-output"></a>

### `output`

[Pure Specification]

<a id="output-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `output` | Immediately before the final response is returned to the caller. | `output` | yes |

<a id="output-request"></a>

#### Request

[`OutputRequest`](REFERENCE.md#agenthooks-outputrequest) ·
[Example](schema/examples/AgentContext/output.json)

<a id="output-response"></a>

#### Response

[`OutputHookResponse`](REFERENCE.md#agenthooks-outputhookresponse) ·
[Example](schema/examples/OutputHookResponse/transform.json)

<a id="output-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [streaming to the caller](#v2-streaming-to-the-caller), and [host obligations](#v2-host-obligations).

<a id="hook-agent_shutdown"></a>

### `agent_shutdown`

[Pure Specification]

<a id="agent_shutdown-timing"></a>

#### When it fires

| `interception_point` | Position in the agent loop | Transformable request member | `transform` permitted |
| --- | --- | --- | --- |
| `agent_shutdown` | Once, after the last `output` of a session or on abnormal termination. | none | no |

<a id="agent_shutdown-request"></a>

#### Request

[`AgentShutdownRequest`](REFERENCE.md#agenthooks-agentshutdownrequest) ·
[Example](schema/examples/AgentContext/agent-shutdown.json)

<a id="agent_shutdown-response"></a>

#### Response

[`AgentShutdownHookResponse`](REFERENCE.md#agenthooks-agentshutdownhookresponse) ·
[Example](schema/examples/AgentShutdownHookResponse/allow.json)

<a id="agent_shutdown-behavior"></a>

#### Behavior

See [ordering](#v2-ordering), [session boundaries](#v2-session-boundaries), and [host obligations](#v2-host-obligations).

<a id="v2-host-and-interceptor-behavior"></a>

## Host and interceptor behavior

<a id="v2-host-obligations"></a>

### Host obligations

[Pure Specification]

For each emission, after obtaining the **combined verdict** ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)) in `enforce`
mode ([Enforcement mode](#v2-enforcement-mode)):

| Combined verdict | Host MUST |
| --- | --- |
| `allow` | Proceed with the action using the hook payload unchanged. Record any warnings. |
| `transform` | Replace the hook's transformable member per [Hook response shapes](#v2-hook-response-shapes) (if not already applied during sequential fold-through, [Sequential profiles](#v2-sequential-profiles)), then proceed with the action using the replacement. |
| `deny` | NOT proceed with the action. At `pre_*` hooks the guarded call MUST NOT be dispatched. At `input` the turn MUST NOT begin. At `output` the response MUST NOT be returned to the caller. This applies equally to a liftable deny that the approval seam did not lift (rejected, unresolved, or never consulted). |

<a id="v2-post-action-block-semantics"></a>

#### Post-action block semantics

At `post_model_call` and `post_tool_call` the action has already executed. A
`deny` (lifted or not, per [Interceptor contract and composition](#v2-interceptor-contract-and-composition)) at these points means the host MUST NOT
incorporate the result into subsequent agent state: the model response or tool
result MUST be discarded as if it had errored, and the host MUST NOT
re-execute the action.

<a id="v2-session-boundaries"></a>

#### Session boundaries

`agent_startup` and `agent_shutdown` have no bracketed action, so block
verdicts there need their own rules:

- A combined `deny` at `agent_startup` means the session MUST NOT
  process any input: no `input`, model, tool, or `output` interception
  point may be emitted afterwards. The host MUST still emit
  `agent_shutdown` (with `summary.reason` = `error`) so the session's
  record trail is closed.
- At `agent_shutdown` there is nothing left to prevent. A block verdict
  is recorded (the fail-closed audit trail is preserved) but imposes no
  further obligation; the host MUST NOT re-execute anything and MUST
  NOT consult the approval seam ([Approval seam](#v2-approval-seam)) for a liftable deny returned at
  `agent_shutdown` — there is no action to approve.

<a id="v2-block-propagation"></a>

#### Block propagation

When a `pre_*` interception point yields a combined block verdict, the host MUST NOT emit the
corresponding `post_*` interception point for that action. The host MUST continue the agent
loop as if the action had failed (e.g., surface a tool error to the model)
unless the host's own semantics terminate the turn.

<a id="v2-failure-handling"></a>

#### Failure handling

A host that fails to construct a valid [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) for an
interception point — including a context that fails the [HooksRequest](#v2-hooksrequest) envelope
check — MUST treat the emission as
`{"decision": "deny", "reason": "host_error:context_invalid"}` without
dispatching to any interceptor. Interceptor failures map one-to-one:

| Failure | Substituted verdict under `on_error: deny` (the default) |
| --- | --- |
| The interceptor raises (or panics) | `deny` `host_error:interceptor_failed` |
| The interceptor exceeds the host's timeout | `deny` `host_error:interceptor_timeout` |
| The returned value fails its per-hook response schema or the semantic rules in [HooksResponse](#v2-hooksresponse), including [Response Extensions](#v2-response-extensions)  | `deny` `host_error:verdict_invalid` |

The substituted deny takes the failing interceptor's **slot**: it
occupies that interceptor's position in the profile's composition
([Aggregation](#v2-aggregation)–[Parallel profiles](#v2-parallel-profiles)), appears at that index in the record's `verdicts` summary,
and carries that index as `decided_by` when it wins ([The interception record](#v2-the-interception-record)). In
`sequential/run_all` and the parallel profiles, other interceptors'
verdicts are unaffected — a single failure does not abort the
emission, it composes as a deny. Host-synthesized messages MUST NOT
include payload-derived content ([Security considerations](#v2-security-considerations)): an exception type name is
acceptable, an exception string is not.

<a id="v2-failure-posture-on-error"></a>

##### Failure posture: `on_error`

Each registration carries one failure posture, `on_error`, with the
values `deny` (the default) and `continue`. A binding in a host
declaration sets it with the `on_error` member ([Bindings](#v2-bindings)) or inherits
the document default `configuration.failure.on_error` ([Members and defaults](#v2-members-and-defaults)); a
code registration sets it through the SDK's registration options,
default `deny`. Host code MUST NOT change the default: a registration
that says nothing is `deny`. `continue` is an administrator's choice,
written in the declaration or passed at registration, and a host that
runs under it MUST say so in its conformance claim ([Claims](#v2-claims)).

`on_error` covers exactly the three failures in the table above: the
interceptor raises or panics, the interceptor exceeds its timeout, and
the returned value fails validation. It covers nothing else. The
following stay fail closed with no knob, whatever `on_error` says:

- a context the host cannot construct or that fails the [HooksRequest](#v2-hooksrequest) envelope
  check (`host_error:context_invalid`, above);
- cancellation of the interceptor's work by the host (a typed
  cancelled outcome of a managed interceptor, [Interceptor contract and composition](#v2-interceptor-contract-and-composition), which the host
  treats as `host_error:interceptor_failed` and never substitutes);
- a transform the host cannot apply (`host_error:transform_invalid`,
  [Transform Verdict](#v2-transform-verdict)) and a transform
  conflict ([Parallel profiles](#v2-parallel-profiles));
- every approval seam failure, including a resolver that raises or
  times out (`host_error:approval_resolver_failed`, [Approval seam](#v2-approval-seam));
- an emission with nothing bound (`host_error:no_interceptor`, [Interceptor contract and composition](#v2-interceptor-contract-and-composition));
- an explicit `deny` an interceptor returned, liftable or not.

A returned `verdict.decision: "transform"` at startup or shutdown fails the
per-hook response schema ([Hook response shapes](#v2-hook-response-shapes)), as do other wrong-hook or malformed replacement
payloads. These failures yield `host_error:verdict_invalid` and follow the
registration's `on_error` policy.

Under `on_error: continue`, when one of the three covered failures
occurs, the host MUST substitute the following verdict in the failing
registration's slot instead of the deny from the table:

```json
{
  "decision": "allow",
  "warnings": [
    {
      "reason": "host_warning:control_failed",
      "message": "<binding id>: <host_error reason>; host continued"
    }
  ]
}
```

where `<host_error reason>` is the reason the table would have given
(`host_error:interceptor_failed`, `host_error:interceptor_timeout` or
`host_error:verdict_invalid`) and `<binding id>` is the binding `id`
([Bindings](#v2-bindings)) or, for a code registration, the registration `name` of
[The interception record](#v2-the-interception-record); a registration with no name uses the label `interceptor-<index>`,
where `<index>` is its registration index written as a decimal integer.
The message carries nothing else: no exception
string, no payload content. The substituted allow:

- is an `allow` for every profile's purposes: it does not
  short-circuit `sequential/first_deny`, it counts as an `allow` under
  `parallel/unanimous`, and `fold_truncated` is not set on its
  account;
- takes the failing registration's slot in the composition and in the
  record's `verdicts` summary, exactly as the substituted deny does;
- is a returned verdict for the [Aggregation](#v2-aggregation) union, so its warning joins the
  combined verdict's `warnings`; it contributes no `result_labels`;
- leaves the hook payload unchanged;
- never wins on its own: it is the lowest severity, so when every
  other verdict is also an allow the combined verdict is an allow with
  `decided_by: null` ([The interception record](#v2-the-interception-record)). The audit handle for a continuation is
  the `substituted_for` member of the slot's `verdicts` entry, not
  `decided_by`;
- is recorded with its cause: the slot's `verdicts` entry carries
  `substituted_for: "<host_error reason>"`, and `verdicts` is REQUIRED
  on the record whenever a substitution happened, in every profile
  ([The interception record](#v2-the-interception-record)).

A binding whose `timeout_ms` is `null` (unbounded) cannot time out, so
`continue` on timeout is moot for it; no refusal follows. A build that
cannot bound execution refuses a numeric timeout at load ([Loading and refusal](#v2-loading-and-refusal), step
8), with or without `continue`.

**Principal notification.** Every substitution under this rule MUST
be announced: the host MUST tell the principal that a control failed
and that the host continued past it, naming the binding and the
`host_error:*` reason. In an interactive session the principal is the
user. Otherwise it is the agent, through the channel the host uses for
its own messages (the same channel [Block propagation](#v2-block-propagation) names for a tool error). The
notice is host-synthesized and MUST be payload-free ([Security considerations](#v2-security-considerations)); the warning
message above is a conformant notice. The notice is owed even when
another verdict in the same emission denies the action, because the
principal needs to know the control is down. Silent continuation is
not conformant. The notice is in addition to the record, never
instead of it.

<a id="v2-interceptor-contract-and-composition"></a>

### Interceptor contract and composition

[Pure Specification]

An interceptor is a callable receiving one [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest)
and returning its matching [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse).
Dispatch and validation MUST use the request's
`interception_point`, not a caller-selected generic verdict schema. A host:

- MUST NOT begin the guarded action until composition (per the declared
  profile, [Composition profiles](#v2-composition-profiles)) is complete and the combined verdict permits it.
- MUST pass each interceptor its own copy of the context; an
  interceptor's in-place mutation of the object it received MUST NOT
  affect enforcement, identity computation, or later interceptors.
- MUST, in `enforce` mode with zero registered interceptors, treat every
  emission as `deny` with reason `host_error:no_interceptor` ([Reserved reasons](#v2-reserved-reasons)). A
  deliberate passthrough is expressed by registering an explicit
  allow-all interceptor. This rule is profile-independent.
- SHOULD bound interceptor execution with a configurable timeout
  (RECOMMENDED default: 5000 ms) and apply [Failure handling](#v2-failure-handling) on breach.

A registered interceptor can use a remote service to compute its
verdict. The in-process callable remains the trusted interceptor ([Trust model and non-goals](#v2-trust-model-and-non-goals))
and returns the [HooksResponse](#v2-hooksresponse) [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) for the context it received. Delegating
computation does not transfer the host's composition or enforcement
obligations. The failure rules in [Failure handling](#v2-failure-handling) and timeout guidance above still
apply. Transport selection, service authentication, and protection of
context data sent to the service are host concerns ([Trust model and non-goals](#v2-trust-model-and-non-goals), [Security considerations](#v2-security-considerations)).

**Timeout ownership.** By default the emitter owns the deadline: it
wraps the interceptor call in its own timer and applies [Failure handling](#v2-failure-handling) on
breach. An interceptor that runs external work (a child process, an
HTTP call) MAY own the deadline instead. Such a **managed
interceptor** returns a typed outcome rather than a bare hook response:
one of `verdict` (carrying the matching [`HooksResponse`](REFERENCE.md#agenthooks-hookresponse)), `timeout`, `cancelled` or
`failed`. The SDK emitter provides this outcome type and a
registration path for it. A managed interceptor:

- MUST receive the resolved bound for its registration (the binding's
  resolved `timeout_ms`, [Bindings](#v2-bindings), or the timeout a code registration
  resolves to) before its first call; the emitter does not wrap it in
  a second timer;
- MUST, on breach, cancel the work and clean it up (kill and reap a
  process, abort a request) before it reports `timeout`; a `timeout`
  outcome means the work is no longer running;
- reports `cancelled` when the host cancelled the work for its own
  reasons (shutdown, the caller went away). A cancelled outcome is
  never a timeout.

The emitter maps the outcomes: `verdict` passes through the
[`HooksResponse`](REFERENCE.md#agenthooks-hookresponse) validation
gate
as any returned value does; `timeout` is the timeout failure of [Failure handling](#v2-failure-handling)
and follows the registration's `on_error`; `failed` is the raise
failure of [Failure handling](#v2-failure-handling) and follows `on_error`; `cancelled` is
`deny host_error:interceptor_failed` and never continues ([Failure posture: on_error](#v2-failure-posture-on-error)). A
host MUST NOT infer a timeout from an ordinary hook response or from a
cancellation, and MUST NOT treat a `timeout` reported without cleanup
as conformant.

<a id="v2-composition-is-host-configuration"></a>

#### Composition is host configuration

How multiple interceptors compose at one emission is a **host
configuration choice**, never something a returned verdict can
influence. Response extensions are non-enforcement metadata ([Response Extensions](#v2-response-extensions));
the host declares — before dispatch — which profile governs execution
and aggregation. The profile in effect MUST be recorded on every
interception record ([The interception record](#v2-the-interception-record)) so records are interpretable without
out-of-band knowledge of host configuration.

<a id="v2-composition-profiles"></a>

#### Composition profiles

The profile set is **closed**: a host MUST NOT invent profiles or
deviate from the semantics below. A host declares which profiles it
supports (per session or per interception point) and MAY expose the
choice to its operator. No profile is mandatory; conformance ([Conformance](#v2-conformance)) is
assessed against exactly the profiles a host declares.

| Profile | Mode | Summary |
| --- | --- | --- |
| `sequential/first_deny` | sequential | Fold-through; first deny short-circuits. Knob: `on_approval: "stop" \| "resume"`. |
| `sequential/run_all` | sequential | Fold-through; nothing short-circuits; severity-max aggregate. |
| `parallel/strictest` | parallel | Snapshot isolation; severity-max aggregate. |
| `parallel/unanimous` | parallel | Snapshot isolation; anything but unanimous `allow` is a disagreement. Knob: `on_disagreement: "deny" \| "approval"`. |

Knob for `parallel/strictest` transform conflicts:
`on_transform_conflict: "deny" | "approval"` ([Parallel profiles](#v2-parallel-profiles)).

**Knob defaults are normative.** When the host does not set a knob the
profile consults, its value is: `on_approval: "stop"`,
`on_disagreement: "deny"`, `on_transform_conflict: "deny"` — the
fail-closed choice in each case. The record's `composition` block
carries the **resolved** values ([The interception record](#v2-the-interception-record)), so two hosts with identical
records behaved identically regardless of how their configuration
spelled the defaults.

**"Parallel" names isolation semantics, not scheduling.** In a parallel
profile every interceptor receives its own copy of the **same,
untransformed** context snapshot; no interceptor observes another's
transform. A host MAY dispatch the interceptors concurrently or
serially — the observable semantics are identical, and the CTK cannot
and does not distinguish them.

Two rejected policies are documented for the record and MUST NOT be
implemented under this version:

- *Quorum (k-of-n allow)*: configuration surface for a weak security
  story — n−k controls silently overridden.
- *Most-permissive-wins*: one permissive interceptor silently bypasses
  every other control, violating the no-silent-bypass invariant ([Design invariants](#v2-design-invariants)).
  Advisory interceptors are what `warnings` and `result_labels` are for.

<a id="v2-aggregation"></a>

#### Aggregation

Aggregation selects **one winning verdict** and unions the metadata:

1. The winner is the highest-severity verdict per the [Verdict](#v2-verdict) order.
   Ties between block verdicts resolve to the lowest registration
   index (that index becomes `decided_by`, [The interception record](#v2-the-interception-record)). Transform ties are
   a conflict **only in parallel profiles** ([Parallel profiles](#v2-parallel-profiles)), where the
   transforms were produced against the same snapshot and cannot
   compose; in sequential profiles transforms composed through the
   fold ([Sequential profiles](#v2-sequential-profiles)), so the last transform returned is the winner.
2. The combined verdict is the winner (or the approval resolution that
   substitutes for it, [Approval substitution](#v2-approval-substitution)), with:
   - `warnings`: the first-seen-ordered union of `warnings` from
     **every** verdict returned in the emission. A verdict the host
     substituted per [Failure handling](#v2-failure-handling) counts as returned, so the
     `host_warning:control_failed` warning of a [Failure posture: on_error](#v2-failure-posture-on-error) continuation
     joins the union. Two warnings are
     equal iff both their `reason` and `message` members are equal;
     duplicates by that test appear once, at first position (two
     continuations stay distinct because each message names its
     binding);
   - `result_labels`: the first-seen-ordered union of labels from every
     **permit** verdict returned in the emission (labels are dropped
     entirely when the emission does not proceed, per [Result labels](#v2-result-labels)). A [Failure posture: on_error](#v2-failure-posture-on-error)
     substituted allow carries no labels.
3. Losing verdicts impose no obligations, but every returned verdict is
   summarized on the record ([The interception record](#v2-the-interception-record)) in multi-verdict profiles.

<a id="v2-sequential-profiles"></a>

#### Sequential profiles

Interceptors are invoked in registration order. When an interceptor
returns `transform` in `enforce` mode, the host MUST replace the hook's
transformable member (per [Transform Verdict](#v2-transform-verdict) and [Hook response shapes](#v2-hook-response-shapes)) **before** invoking
the next interceptor, so each interceptor observes the context as
already transformed by its predecessors. In `evaluate_only` mode the
transform is validated but not applied ([Enforcement mode](#v2-enforcement-mode)), so later interceptors
observe the untransformed context. A transform that fails to apply
([Transform Verdict](#v2-transform-verdict)) becomes a `deny` with the corresponding `host_error:*` reason
and — in both sequential profiles — short-circuits. When that
short-circuit (or any other) leaves registered interceptors uninvoked,
the record sets `fold_truncated: true` ([The interception record](#v2-the-interception-record)) in **either** sequential
profile.

**`sequential/first_deny`.** The first `deny` (liftable or not)
short-circuits: remaining interceptors are NOT invoked. If the deny is
liftable and a resolver is registered, the host consults the approval
seam ([Approval seam](#v2-approval-seam)). Then, per the `on_approval` knob:

- `"stop"`: an allow resolution becomes the combined verdict and the
  emission ends — interceptors after the denying one are never
  invoked. It adds no transform; any earlier fold-through replacements
  remain in the current context. The record MUST set
  `fold_truncated: true` (interceptors were skipped) and
  `resolved_by: "approval"`, so the truncation is never silent.
- `"resume"`: an allow resolution substitutes for the denying
  interceptor's verdict, leaves the current folded context unchanged,
  and the fold continues with the next interceptor. Each subsequently
  encountered liftable deny MUST be consulted in turn (consultations
  are bounded by the number of registered interceptors), so two
  conformant hosts never diverge on which denies were offered to the
  resolver. The record sets `resolved_by: "approval"`;
  `fold_truncated` is `true` only if the emission still ended before
  every interceptor ran (e.g., a later plain deny).

A rejected or unresolved resolution leaves the deny standing as the
combined verdict in either knob position.

If no interceptor returned `deny`, the combined verdict is the last
`transform` returned, or `allow` — with metadata unioned per [Aggregation](#v2-aggregation).

**`sequential/run_all`.** Every interceptor runs, in order, regardless
of intermediate verdicts; transforms fold through for visibility
exactly as above. The combined verdict is the severity-max aggregate
([Aggregation](#v2-aggregation)). Two consequences the record makes legible:

- Interceptors after a decisive deny still run and evaluate content
  that will never execute; their verdicts appear in the record's
  `verdicts` summary.
- On a combined deny, folded transforms are discarded — nothing
  proceeds, so nothing was transformed for enforcement purposes
  (`enforced_identity` still reflects the folded context, preserving
  the audit trail of what interceptors observed).

Approval in `run_all`: the seam is consulted **at most once per
emission**, and only when the aggregate winner is a liftable deny and
**every** deny returned in the emission carries an `approval` block (a
single plain deny makes lifting pointless — severity already decided).
A resolution carrying `allow` lifts the entire deny set and becomes the combined
verdict; it proceeds with the context produced by the sequential fold and does
not add a transform. A rejected or unresolved resolution leaves the
aggregate deny standing.

<a id="v2-parallel-profiles"></a>

#### Parallel profiles

Every interceptor receives an isolated copy of the same untransformed
snapshot. No transform is applied during dispatch; there is no fold.

**`parallel/strictest`.** The combined verdict is the severity-max
aggregate ([Aggregation](#v2-aggregation)). If the winner is a `transform`:

- Exactly one interceptor returned `transform` → the host applies it
  ([Hook response shapes](#v2-hook-response-shapes)) and proceeds.
- Two or more returned `transform` → **conflict**: transforms produced
  against the same snapshot do not compose (neither transformer saw
  the other's output, and application order would be arbitrary). Per
  `on_transform_conflict`:
  - `"deny"`: the combined verdict is
    `{"decision": "deny", "reason": "host_error:transform_conflict"}`.
  - `"approval"`: the host synthesizes a liftable deny with reason
    `host_error:transform_conflict` and consults the seam ([Approval seam](#v2-approval-seam)); the
    resolver MAY approve with `allow` or reject. An allow proceeds with
    the original snapshot; neither conflicting transform is applied.

If the winner is a liftable deny (and no plain deny was returned), the
host consults the seam at most once; an allow resolution becomes the
combined verdict. Lower-severity transforms returned by other
interceptors are NOT applied — they lost the aggregation; they appear
in the record's `verdicts` summary.

**`parallel/unanimous`.** The combined verdict is `allow` (with
metadata unioned per [Aggregation](#v2-aggregation)) iff **every** interceptor returned `allow`.
Any other outcome — any deny or any transform — is a **disagreement**.
Per `on_disagreement`:

- `"deny"`: the combined verdict is
  `{"decision": "deny", "reason": "host_error:composition_disagreement"}`.
- `"approval"`: the host synthesizes a liftable deny with reason
  `host_error:composition_disagreement` and consults the seam; the
  allow resolution becomes the combined verdict; it does not apply any
  transform that contributed to the disagreement.

A host wanting transforms to participate in aggregation uses
`parallel/strictest`; `unanimous` is deliberately strict.

<a id="v2-approval-substitution"></a>

#### Approval substitution

Whenever a profile consults the approval seam and receives a resolution
carrying `allow`, that allow **substitutes** for the verdict (or
synthesized verdict) that triggered the consultation, at that
verdict's position in the profile's semantics. `decided_by` ([The interception record](#v2-the-interception-record))
remains the index of the interceptor whose liftable deny was consulted
(or `null` for a synthesized one); `resolved_by: "approval"` records
the substitution. A [Failure posture: on_error](#v2-failure-posture-on-error) substitution is a different thing and is
recorded by `substituted_for` on the slot's `verdicts` entry;
`resolved_by` is unaffected by it.

<a id="v2-host-declaration-document"></a>

#### Host declaration document

[Pure Specification]

<a id="v2-purpose-and-scope"></a>

##### Purpose and scope

A host MAY load its configuration ([Composition is host configuration](#v2-composition-is-host-configuration), [Enforcement mode](#v2-enforcement-mode), [Identity provider](#v2-identity-provider), [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results)), its
declared surface ([Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results)) and its interceptor bindings from one JSON
document, the **host declaration**. The document is validated by
`spec/draft/schema/generated/HostDeclaration.json` and by the rules of this
section, which the schema cannot express. It selects behaviour the
host already implements. It MUST NOT add behaviour, load code, or
widen the surface beyond what the host's code reports. A declaration
that names anything the host cannot honour is refused at load, before
any emission ([Loading and refusal](#v2-loading-and-refusal)); nothing is narrowed, defaulted past the code's
capability, or partially applied.

Configuration in code without a `HostDeclaration` remains conformant. Records
do not distinguish declaration-built and code-configured hosts ([Records](#v2-records)).

<a id="v2-members-and-defaults"></a>

##### Members and defaults

One JSON object, UTF-8. Every object is open ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)): the loader ignores
members this version does not define, so a misspelled member name is
silently ignored rather than refused. Members whose
order carries no meaning are sets; `bindings` is an ordered list.

See [`HostDeclaration`](REFERENCE.md#agenthooks-hostdeclaration) and its
[`Configuration`](REFERENCE.md#agenthooks-configuration) for fields and defaults.

[Example](schema/examples/HostDeclaration/document-policy.json)

`extensions` is kept verbatim and never read by the loader, which checks the key
grammar only and does not check namespaces; the reserved namespaces of
[Request extensions](#v2-request-extensions) bind the writer of the document, not the loader. This differs
from binding kinds on purpose. A kind is a key the loader resolves, so
a reserved segment would let a host kind shadow a kind this
specification or the conformance kit defines later, and the registry
refuses it ([Bindings](#v2-bindings)). An extension value is never read or resolved by
the loader, only carried, and a later revision of this specification
MAY define content under its own namespaces; a loader that refused
those keys today would refuse such documents. Integer members
are written as JSON integers without a fraction or an exponent
(`5000`, not `5000.0` or `5e3`); the loader refuses the other forms as
`invalid_field` even where a schema validator accepts them.

Defaults fail closed. A knob the declared profile does not consult
MUST be refused, never cleared. A consulted knob left unset takes its
[Composition profiles](#v2-composition-profiles) default, and the resolved value is what [The interception record](#v2-the-interception-record) records.

**Resolved form.** Loading produces the resolved declaration: every
default filled, composition knobs resolved exactly as [Composition profiles](#v2-composition-profiles) resolves
them, `surface` filled from the host when absent, each binding's `at`,
`timeout_ms` and `on_error` filled, `$schema` dropped, sets sorted (interception
points in [Interception points](#v2-interception-points) lifecycle order, everything else lexically), bindings in
document order, the defined `host` members (`name`, `version`)
unchanged, `id`, top-level `extensions` and each binding's opaque
`config` verbatim, `surface.profiles` (when stated) reduced to the
defined profiles, each carrying only the support list of the knob it
consults, and every other unknown member dropped at every level ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)).
Its RFC 8785
canonical JSON is the equivalence oracle of [Equivalence and sealing](#v2-equivalence-and-sealing). The resolved form
is the selected specification's shape. Under this draft,
`failure.on_error` and each binding's `on_error` are filled (`deny`
unless the document said otherwise); `spec` keeps the selected version.

**Bounds.** A document is at most 1 MiB of text (the value path is
measured after serialization), nests at most 32 levels, and carries at
most 256 bindings. Ids and registered names are at most 64 characters,
kinds 128, `exposure_bound` and refusal details 512. Exceeding a bound
is a refusal, never a truncation. `records.max_buffered` stops at
2^53 - 1 because RFC 8785 canonicalization ([The jcs-sha256 provider](#v2-the-jcs-sha256-provider)) refuses integers above it, so
the bound itself never blocks canonicalisation.

<a id="v2-surface"></a>

##### Surface

[`Surface`](REFERENCE.md#agenthooks-surface) is the [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results) declared surface in
file form.

[Example](schema/examples/HostDeclaration/streaming-document-policy.json)

The surface MUST satisfy the [Capability subsetting](#v2-capability-subsetting) floor (`agent_startup`, `input`,
`output`, `agent_shutdown` present; model and tool points omitted only
in pairs), and `model_calls` is listed iff both model points are,
`tool_calls` iff both tool points are. `incremental_output` requires
`buffered_output: false` and both model points (it is mediated at
`post_model_call`, [Streaming model responses](#v2-streaming-model-responses)), so a surface naming it MUST also list
`model_calls`. The configured composition MUST sit inside the declared
surface: the profile present, each resolved knob value in the
supported set.

Every stated member MUST be a subset of what the host's code reports,
and the configured posture MUST equal the one the code implements.
When `surface` is absent the resolved document carries the host's own
surface verbatim, streaming posture included: a host that mediates
incrementally resolves to `buffered_output: false` with the exposure
bound its code enforces. That default is always honourable and never a
guess. When `surface` is present, a member it omits is filled from the
host's surface (`buffered_output` defaults to `true`), and a finding
on a filled or defaulted member MUST say that the document does not
state it. A document a conformance claim cites MUST carry an explicit
`surface`, so the file stands on its own.

This version defines no includes, overlays or layering: the host loads
one document, and the channel that delivers it decides which. A vendor
whose code knows its surface ships the document a claim cites; an
operator's document may omit `surface` and state configuration and
bindings only.

<a id="v2-bindings"></a>

##### Bindings

See [`Binding`](REFERENCE.md#agenthooks-binding) for the envelope and inherited
defaults. An unknown binding `on_error` value is treated as `deny` ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)).

`kind` is a lookup key into the host's registry and nothing more. It is
never a path, class name, URL or module the loader interprets. At least
one dot is required so every kind carries a namespace the host
controls. The first segments `agent_hooks` and `ctk` are reserved: this
specification owns the first, the conformance kit the second. This
specification defines no kinds. An SDK MAY ship an allow-all
interceptor as a helper a host registers under a kind it names; that is
the explicit passthrough [Interceptor contract and composition](#v2-interceptor-contract-and-composition) asks for, active only when the host
registered it.

The host registers **kind resolvers** in code. A kind resolver turns
`(config, binding context)` into one interceptor or refuses. The
binding context carries the binding's `id`, `kind`, resolved `at` set,
resolved timeout and resolved `on_error`, the `host` block and the
selected specification version. A resolver that returns a managed interceptor ([Interceptor contract and composition](#v2-interceptor-contract-and-composition))
hands it the resolved timeout from this context.
Resolvers run at load, with host trust, once per binding, in array
order, after every kind has been checked to exist. A resolver that
returns an error, raises, or returns something other than an
interceptor refuses the document (`declaration_error:binding_rejected`)
and all work is discarded. A resolver MUST validate its config and
refuse anything it does not understand, MUST NOT execute content from
the document, and SHOULD do no I/O before the interceptor's first call.
The interceptor it returns is the trusted in-process callable of [Interceptor contract and composition](#v2-interceptor-contract-and-composition); if
it fronts a remote service, transport and authentication are the
resolver's concern, as today. Refusal messages, from the loader and
from resolvers, MUST NOT echo `config`.

Array order is dispatch order. At point P the interceptors that run are
the bindings whose `at` includes P, in array order.
`interceptors_registered` on the record at P is the count of that list;
`verdicts[].index` and `decided_by` index into it; `verdicts[].name` is
the binding `id`. A surface point with no binding behaves per [Interceptor contract and composition](#v2-interceptor-contract-and-composition): in
`enforce` mode every emission there is `deny host_error:no_interceptor`.
`bindings` is REQUIRED so that an empty-deny host (zero bindings) is
written down rather than arrived at by omission.

<a id="v2-loading-and-refusal"></a>

##### Loading and refusal

Loading is a pipeline. Each step runs only if the one before it passed,
so a given document yields one refusal class on every SDK:

| Step | Check | Class |
| --- | --- | --- |
| 1 | Read (path only): regular file, at most 1 MiB, strict UTF-8, no byte-order mark | `unreadable` |
| 2 | Parse: one JSON object, no duplicate keys, depth at most 32, at most 1 MiB of text | `malformed` |
| 3 | `spec` present and naming a specification version the loader supports | `spec_unsupported` |
| 4 | Types, patterns, ranges, required-iff rules of known members | `invalid_field` |
| 5 | Internal consistency ([Members and defaults](#v2-members-and-defaults), [Surface](#v2-surface), [Bindings](#v2-bindings)): the floor and pairs, knobs under the consulting profile, the composition inside a stated `surface.profiles`, `incremental_output` with `buffered_output: false` and with `model_calls`, `at` within the surface, unique binding ids | `inconsistent` |
| 6 | Everything the surface and configuration name is honoured by the host's code, including an unknown value that has no [Unknown members and unknown values](#v2-unknown-members-and-unknown-values) fallback, and including the filled defaults and the configured profile and knob values against the host's profiles; a numeric timeout on a build that cannot bound execution | `surface_unsupported` |
| 7 | The custom identity provider, approval resolver and approval redactor named are registered | `reference_unresolved` |
| 8 | Every binding kind has a registered resolver (all checked before any runs) | `kind_unknown` |
| 9 | Resolvers run in array order; the first error, exception or non-interceptor return | `binding_rejected` |
| 10 | Construct the emitter and seal it ([Equivalence and sealing](#v2-equivalence-and-sealing)) | none |

Unknown members and unknown values are not refused at any step ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)): an
unknown member is dropped, and an unknown value takes its [Unknown members and unknown values](#v2-unknown-members-and-unknown-values) fail-safe
meaning or is refused at step 6 where none exists. Step 4 also refuses an integer token outside the I-JSON safe range
([RFC 7493]: magnitude above 2^53 - 1) anywhere in the document,
`config` values included, as `invalid_field` at the token's pointer,
so every accepted document has the RFC 8785 canonical form the [Equivalence and sealing](#v2-equivalence-and-sealing)
oracle relies on.

Refusals are construction errors, not verdicts. The [Reserved reasons](#v2-reserved-reasons) reasons are
the vocabulary of a synthesized deny on an emission that happened; a
refused document happens before any emitter exists, so there is no
context, record or verdict to carry a reason, and a load failure MUST
NOT look like an emission result in an audit log. Refusal has its own
namespace, `declaration_error:<class>`, with ten classes:

| Class | Covers |
| --- | --- |
| `declaration_error:unreadable` | not a regular file, over 1 MiB, not strict UTF-8, byte-order mark, I/O error |
| `declaration_error:malformed` | not JSON, root not an object, duplicate key, depth over 32, text over 1 MiB, non-finite number from the value path |
| `declaration_error:spec_unsupported` | `spec` missing, naming no specification version the loader supports, or a malformed value |
| `declaration_error:unknown_field` | retained in the code set; no step of this pipeline produces it, because an unknown member is ignored ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)) |
| `declaration_error:invalid_field` | wrong type, pattern, range, a required-iff rule, or an integer token outside the I-JSON safe range anywhere in the document |
| `declaration_error:inconsistent` | a step 5 rule |
| `declaration_error:surface_unsupported` | a step 6 mismatch |
| `declaration_error:reference_unresolved` | an unregistered provider, resolver or redactor name |
| `declaration_error:kind_unknown` | a binding kind with no resolver |
| `declaration_error:binding_rejected` | a resolver refused |

An error carries the class, a list of findings (a JSON pointer such as
`/bindings/1/kind` and a detail) and, for `spec_unsupported`, the
accepted set. A document with several problems at one step reports
them all under that step's class. Findings name pointers, members,
kinds and ids; they MUST NOT echo `config`, because load errors are
logged and `config` may hold secrets. Refusal MUST happen before any
emitter exists and MUST leave no record. A loader MUST NOT narrow a
document, default it past the code's capability, or apply it in part.

Duplicate keys are refused on text input (steps 1 and 2) so a schema
validator in a settings pipeline and the loader cannot disagree on
which value loaded. The value path cannot see them; the host's parser
already collapsed them.

The machine-readable inventory is the `DeclarationErrorCode` schema
(`spec/draft/schema/generated/DeclarationErrorCode.json`), listed in
pipeline order.

<a id="v2-equivalence-and-sealing"></a>

##### Equivalence and sealing

An emitter built from a declaration is a function of the resolved
declaration and the host's registry. Three construction paths yield
the same emitter:

- from a file path: step 1, then the JSON text path;
- from JSON text: steps 2 to 10;
- from a value built in code, through a builder with one setter per
  member and one call per binding: the value is serialized and handed
  to the JSON text path, so the code path is validated by the same
  function, with the same classes, as a file.

Equal resolved declarations and equal registries MUST yield
byte-identical interception records for the same context sequence.
Timing is excluded; records never carry it.

An emitter built from a declaration is **sealed**: it MUST refuse later
registration and reconfiguration (composition, identity provider,
timeouts, failure posture, approval redactor, record bound). Otherwise the declaration
would not be what ran. Changing where records go (the record sink,
draining the buffer) stays allowed; it changes delivery, not content.

The constructor and setters a host uses today stay a conformant way to
configure a host. They do not pass through the loader, carry no
declaration, are not sealed, and their records are unchanged.

<a id="v2-records"></a>

##### Records

The [The interception record](#v2-the-interception-record) record has no `declaration` member and does not identify whether
configuration came from a document or code. Its existing `spec` identifies
the specification contract. No configuration metadata reaches the record:
not the `id`, a digest, the
path, kinds, configs, the host name or resolver names. A binding's
`on_error` does not reach the record either; what a continuation
leaves there is `substituted_for` ([The interception record](#v2-the-interception-record)), a reserved reason from the
closed [Reserved reasons](#v2-reserved-reasons) set, and the `host_warning:control_failed` warning, whose
message carries the binding `id` that `verdicts[].name` already
carries.

With per-point bindings ([Bindings](#v2-bindings)), `interceptors_registered` is the
number of interceptors bound at the emitted point, `verdicts[].index`
and `decided_by` index into that list in dispatch order, and
`verdicts[].name` is the binding `id`. For a host without `at`
filters the values equal what they are today.

A host SHOULD log the selected specification version, the document `id` and the
`jcs-sha256` digest of the document once at load, outside the record
stream, so an operator can match a running host to a pushed document.

<a id="v2-declaration-conformance"></a>

##### Declaration conformance

The CTK capability `host_declaration` declares that the host builds its
emitter from a declaration document through the loader. A host that
declares it MUST build its emitter from the declaration the CTK
supplies, together with the CTK's registry, and MUST surface refusal
as a load outcome, never as a run. The `declaration/*` vector parts
(`conformance/draft/vectors/AH-CTK-120` onwards) are gated on it. The
runner proves the construction paths of [Equivalence and sealing](#v2-equivalence-and-sealing) on every such vector
and refuses to pass a vector whose paths diverge.

A host MAY present its [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results) surface as a host declaration document
with an explicit `surface`. When it does, the CTK resolves that
document against the host's code surface before any vector runs and
assesses the run against the resolved surface, so what the CTK ran
against is what the claim cites ([Claims](#v2-claims)).

<a id="v2-enforcement-mode"></a>

### Enforcement mode

[Pure Specification]

A host MUST support two modes, selected per session or per interception point:

| Mode | Behaviour |
| --- | --- |
| `enforce` | The host honours combined verdicts per [Host obligations](#v2-host-obligations). |
| `evaluate_only` | The host invokes interceptors per the declared profile and records verdicts but proceeds with every action as if the combined verdict were `allow`. The host MUST validate `transform` per [Hook response shapes](#v2-hook-response-shapes) but MUST NOT apply it. The host MUST NOT consult the approval seam. The host MUST NOT present an `evaluate_only` outcome as enforcement to any downstream system. |

<a id="v2-approval-seam"></a>

### Approval seam

[Pure Specification]

The approval seam is how a **liftable deny** ([Verdict](#v2-verdict)) may be lifted. The
host consults a registered **approval resolver** exactly when the
composition profile in effect says to ([Sequential profiles](#v2-sequential-profiles)–[Approval substitution](#v2-approval-substitution)), and never at
`agent_shutdown` ([Session boundaries](#v2-session-boundaries)) or in `evaluate_only` mode ([Enforcement mode](#v2-enforcement-mode)).

[`ApprovalRequest`](REFERENCE.md#agenthooks-approvalrequest) ·
[Example](schema/examples/ApprovalRequest/collection-access.json)

[`ApprovalResolution`](REFERENCE.md#agenthooks-approvalresolution) ·
[Example](schema/examples/ApprovalResolution/approve-allow.json) ·
[Example](schema/examples/ApprovalResolution/reject.json) ·
[Example](schema/examples/ApprovalResolution/unresolved.json)

- `approve` substitutes the permit per [Approval substitution](#v2-approval-substitution) and does not transform the hook context.
- `reject` leaves the triggering deny (or the resolver's deny) as the combined verdict.
- `unresolved` means the resolver could not decide. The host MUST treat it as
  `deny` with `host_error:approval_unresolved`.
- **Echo rule.** The resolution's `context_identity` MUST equal the
  request's, byte for byte (`null` echoes as `null`). A mismatch MUST
  be rejected with `host_error:approval_identity_mismatch`. This is
  the only normative constraint on the identity value itself; how it
  is computed is the identity provider's concern ([Identity provider](#v2-identity-provider)).
- A host with no registered resolver enforces the liftable deny as a
  plain deny. This is conformant behaviour, not an error; the record
  shows no resolution was obtained.
- A resolver that raises or times out MUST yield
  `deny` with `host_error:approval_resolver_failed`.
- **Resolution validation order.** A host MUST validate a resolution
  in this order, substituting the named deny at the first failure:
  1. echo rule (above) → `host_error:approval_identity_mismatch`;
  2. `outcome` is one of the three values, and `verdict` is present
     exactly when `outcome != "unresolved"` →
     `host_error:approval_resolver_failed`;
  3. the carried `verdict` passes the relevant allow- or deny-verdict
     schema for its outcome →
     `host_error:verdict_invalid`;
  4. outcome/verdict consistency (`approve` carries an allow,
     `reject` carries a deny) → `host_error:verdict_invalid`.

  The order is normative so that independently implemented hosts
  report the same reason for the same malformed resolution. The generated
  approval schema enforces these outcome-specific allow/deny shapes. Response
  `extensions` are not copied into an approval verdict merely because the
  response carries them.

The `context_identity` presented in the request is computed by the
identity provider from the context **as presented to the resolver** —
at consultation time, after any transforms that folded earlier in a
sequential dispatch, **and after any host redaction applied for the
request**. Binding the approval to the identity of what was actually
shown to the approver prevents an approval obtained for one content
from being replayed against another (when the provider is
content-derived, [Identity provider](#v2-identity-provider)).

**Redaction seam.** The approval resolver is the contract's primary
out-of-process egress (ticketing UIs, chat approvals). A host MAY
register an **approval redactor** — a pure function producing the
context to place in the ApprovalRequest — to minimize that egress.
Rules:

- the request's `context_identity` is computed over the **redacted**
  context (above), so the echo rule and replay defence still hold for
  exactly the bytes the approver saw;
- the record's `input_identity`/`enforced_identity` are unaffected —
  they bind the enforcement path, not the approval egress;
- a redactor that raises or panics fails the consultation closed as
  `deny host_error:approval_resolver_failed`;
- hosts SHOULD document removed content under
  `extensions.<host>.redacted`: an array of strings identifying removed
  request fields.

<a id="v2-context-identity-and-the-interception-record"></a>

### Context identity and the interception record

[Pure Specification]

<a id="v2-identity-provider"></a>

#### Identity provider

`context_identity` is an **opaque string** produced by the host's
declared **identity provider** — a pure function
`AgentContext -> string`. This specification imposes exactly two rules
on the value, both already stated where they apply:

1. the **echo rule** ([Approval seam](#v2-approval-seam)): the identity presented in an
   ApprovalRequest returns unchanged in its resolution;
2. the **record rule** ([The interception record](#v2-the-interception-record)): the identities in effect (or explicit
   `null`) and the provider's name appear on every record.

A host declares one of:

| `identity_provider` | Meaning |
| --- | --- |
| `"jcs-sha256"` | The default provider defined in [The jcs-sha256 provider](#v2-the-jcs-sha256-provider). Shipped by every SDK; in effect unless the host configures otherwise. |
| `"<host-defined>"` (matching `^[a-z][a-z0-9_-]*$`, not starting with `jcs`) | A host-supplied function. The CTK verifies the echo and record rules against it; the golden identity vectors do not apply. |

Content-derived identities are unsalted deterministic hashes (see [Security considerations](#v2-security-considerations));
deployments that need non-linkable records SHOULD declare a keyed
custom provider and are RECOMMENDED to name it `hmac-sha256-<key-id>`
so conformance claims remain comparable.
| `null` | No identity. Approvals bind only by request/response correlation; records carry `null` identities and self-describe as **unbound**. Permitted, but the record and any conformance claim ([Claims](#v2-claims)) MUST state it — honest absence over pretend presence. |

**Name rules are enforced, not advisory.** A host (and every SDK
constructor) MUST reject a host-defined provider name that does not
match `^[a-z][a-z0-9_-]*$` or that begins with `jcs` — the `jcs`
prefix is reserved so a custom function can never claim golden-vector
semantics on records.

**Failure semantics.** A declared provider that raises, panics, or
returns a non-string MUST fail the emission closed as `deny`
`host_error:context_invalid` before any interceptor runs — a provider
that cannot compute MUST NOT silently unbind the emission (null
identities under a declared provider are reserved for the [The jcs-sha256 provider](#v2-the-jcs-sha256-provider)/[HooksRequest](#v2-hooksrequest)
rejection shape, where the combined verdict says so).

**Determinism.** A provider SHOULD be a pure function of the context;
a non-deterministic provider breaks approval binding ([Approval seam](#v2-approval-seam)) and audit
correlation across records. A conformance claim ([Claims](#v2-claims)) MUST disclose
whether the declared provider is content-derived.

The identity provider is inside the host process and fully trusted
([Trust model and non-goals](#v2-trust-model-and-non-goals)): it receives the raw context and produces the sole value the
approval seam binds to.

<a id="v2-the-jcs-sha256-provider"></a>

#### The `jcs-sha256` provider

`context_identity(ctx)` is `"sha256:" + lowercase_hex(SHA-256(canonical_json(ctx_rc)))`
where:

- `canonical_json` is RFC 8785 (JSON Canonicalization Scheme):
  object members sorted by UTF-16 code units, numbers per ECMA-262
  `Number::toString`, minimal RFC 8259 string escapes, no
  insignificant whitespace. The canonical Rust core delegates to an
  RFC 8785 implementation; every binding inherits it, and the golden
  vectors in `conformance/golden/identity.json` pin the exact bytes.
- `ctx_rc` is the **closed** required+conditional projection of `ctx`
  for its interception point: exactly the fields marked required in
  the per-point `*Request.json` schemas under `spec/draft/schema/generated/`, including
  the nested subfield whitelists (`model.{id}`, `tool_call.{id,name,args}`,
  `tool_result.{value,is_error}`,
  `response.{content,tool_calls,finish_reason}`, `input.{content,role}`,
  `agent_init.{tools_registered}`, `output.{content}`,
  `summary.{reason}`). All other members — optional and namespaced
  fields and nested optional subfields such as `tool_result.duration_ms`
  or `tool_call.content_hash` — are excluded, so adding optional data
  never perturbs the identity.

**Input domain (fail closed, never normalize).** RFC 8785 defines
canonical bytes only for I-JSON ([RFC 7493]) data. The provider MUST
reject — as `deny` with `host_error:context_invalid` and a
remediation-detail message (e.g., *"integer exceeds 2^53;
string-encode 64-bit identifiers, see [Value domain](#v2-value-domain)"*) — any context whose
projection contains:

- an integral number outside ±(2⁵³−1) (canonicalization would silently
  round it, making the identity non-injective);
- a non-finite number or a lone surrogate (not representable; in
  practice these fail at the parse funnel before the provider runs,
  and SDK marshalling guards reject them uniformly per [Value domain](#v2-value-domain)).

The provider never rewrites a value to make it canonicalizable.

**No identity over a guessed preimage.** The provider MUST reject a
context whose `interception_point` is absent or outside the closed [Interception points](#v2-interception-points)
set — a preimage assembled for a guessed point would produce a
real-looking identity for a context the schema forbids. More broadly,
a host MUST validate the [HooksRequest](#v2-hooksrequest) envelope (required core and per-point
conditional fields, presence and JSON type) **before** dispatching any
emission; an invalid envelope is the [Failure handling](#v2-failure-handling) `context_invalid` deny — no
interceptor runs, no identity is computed, and the record carries
best-effort envelope fields with `null` identities and the fail-closed
verdict, never a plausible one.

<a id="v2-the-interception-record"></a>

#### The interception record

A host MUST produce one **InterceptionRecord** per emission. The record
is payload-free: it carries no context or transform payload. The record
MUST carry the **payload-free projection** of the combined verdict,
not the verdict verbatim:

- `decision`, `reason`, `result_labels`, and warning/message `reason`
  fields are kept as-is;
- `message` and each `warnings[].message` are truncated to at most
  256 UTF-8 bytes (on a character boundary, with a trailing `…` when
  truncated);
- `approval` presence is kept but its members are stripped (an empty
  object);
- the `transform` member and every replacement payload are DROPPED, including
  nested input, messages, response, args, result value, and output content; the
  `decision: "transform"` is retained;
- `evidence` is kept with its defined members (`artefact`,
  `verification_pointers`) — it is an opaque offline pointer by design
  ([Evidence](#v2-evidence)) and is bounded by the [Evidence](#v2-evidence) size cap;
- unknown members ([Unknown members and unknown values](#v2-unknown-members-and-unknown-values)) of the verdict, of each `warnings[]` entry and
  of `evidence` are not carried into the record; the projection is built
  from the defined members above.

The projection guarantees: a record never contains target-derived
content beyond what an interceptor deliberately placed in a bounded
`reason`/truncated `message`, and its size is bounded by the [Evidence](#v2-evidence)
evidence cap plus fixed-size members. The full combined verdict
remains available to the host in-process; only the record is
projected. A host MUST NOT persist the unprojected verdict in place
of the record.

See [`InterceptionRecord`](REFERENCE.md#agenthooks-interceptionrecord) for the
wire shape and field meanings.

[Example](schema/examples/InterceptionRecord/allow.json) ·
[Example](schema/examples/InterceptionRecord/approved-transform.json) ·
[Example](schema/examples/InterceptionRecord/continued-after-timeout.json)

**Identity and attribution.** Both identities are `null` when the provider is
`null` or the emission was rejected before dispatch. In the latter case the
combined verdict is `deny host_error:context_invalid` (see [HooksRequest](#v2-hooksrequest) and [Identity provider](#v2-identity-provider)–[The jcs-sha256 provider](#v2-the-jcs-sha256-provider)).
The enforced identity equals the input identity when no transform was applied
and always in `evaluate_only` mode. A [Failure handling](#v2-failure-handling) failure deny carries the failing
interceptor's `decided_by` index in every profile. A [Failure posture: on_error](#v2-failure-posture-on-error) substituted allow
does not carry that index; a pure-allow combination has `decided_by: null`.
Transform-application failures ([Transform Verdict](#v2-transform-verdict)) and profile-synthesized verdicts
(`transform_conflict`, `composition_disagreement`, `no_interceptor`,
identity-provider rejection) also have `decided_by: null`.

**Composition and continuation.** The recorded composition MUST include the
resolved values for exactly the knobs the profile consults. The record MUST
include `verdicts` in multi-verdict profiles and whenever any slot was
substituted under `on_error: continue`; it is otherwise optional in
`sequential/first_deny`. Slot names MUST be payload-free. A substituted slot
records the failure in `substituted_for` alone, not `reason`, so readers do not
mistake the substituted allow for a deny. An auditor can count continuations
from those slots and detect skipped interceptors from `interceptors_registered`,
`verdicts`, and `fold_truncated`.

**Host projection failure.** The reserved reasons of [Reserved reasons](#v2-reserved-reasons) assume an
emission: a context reached the emitter and something about it or its
dispatch failed. A fault in the host's **own projection to the wire**
— the host cannot construct a [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest) for a point at all
(e.g. a tool-call argument's property getter throws during to-wire
conversion at the chat seam) — happens before anything exists to
emit, and a host without further provision can only fail the action
closed **recordless**, leaving the trail silently shorter than the
session. A host MUST still fail the guarded action closed in
`enforce` mode, and SHOULD produce an interception record for the
failed emission: the payload-free projection of a synthesized `deny`
with reason `host_error:context_invalid` ([Reserved reasons](#v2-reserved-reasons) — the host could not
construct a schema-valid context) whose OPTIONAL `message` names the
failure **type or path only**, never the content that failed to
project ([Security considerations](#v2-security-considerations)); `input_identity` and `enforced_identity` `null` under
the declared provider (a pre-dispatch rejection); `decided_by:
null`, no `verdicts` entries, and `interceptors_registered` reporting
the registration count — no interceptor ran. `timestamp` is present
when the host has one. The record is produced
in both enforcement modes; in `evaluate_only` it documents the host
fault without implying enforcement ([Enforcement mode](#v2-enforcement-mode)) — the action failed on its
own, not on a verdict. SDK emitters expose this as the
`record_host_failure` affordance (per-language naming), delivered
through the same record stream (sink, then buffer) as every emission.

*Informative — OpenTelemetry alignment.* The optional context fields
`usage.prompt_tokens`/`usage.completion_tokens` ([Hook request fields](#v2-hook-request-fields)) correspond to
the OTel GenAI semantic-convention attributes `gen_ai.usage.input_tokens`/
`gen_ai.usage.output_tokens`, and the record's `trace` block carries
W3C Trace Context identifiers as used by OTel spans. Hosts emitting
both planes SHOULD map these pairs directly rather than inventing a
divergent naming.

<a id="v2-reserved-reasons"></a>

### Reserved reasons

[Pure Specification]

A host MUST use the following `reason` values, and only these, when it
synthesizes a `deny` verdict per [Failure handling](#v2-failure-handling), [Hook response shapes](#v2-hook-response-shapes), [Parallel profiles](#v2-parallel-profiles), [Approval seam](#v2-approval-seam), or [The interception record](#v2-the-interception-record) (host
projection failure). An interceptor MUST NOT emit a
`reason` beginning with `host_error:`.

| Reason | Cause |
| --- | --- |
| `host_error:context_invalid` | The host could not construct a schema-valid [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest), or the `jcs-sha256` provider rejected its value domain ([The jcs-sha256 provider](#v2-the-jcs-sha256-provider)). |
| `host_error:interceptor_failed` | An interceptor raised or returned a non-JSON value. |
| `host_error:interceptor_timeout` | An interceptor exceeded the host's timeout. |
| `host_error:verdict_invalid` | An interceptor returned a value that fails the matching hook response schema defined in [HooksResponse](#v2-hooksresponse)|
| `host_error:transform_invalid` | A validated whole-member replacement could not be applied ([Transform Verdict](#v2-transform-verdict)). |
| `host_error:transform_conflict` | Two or more transforms against the same snapshot in a parallel profile ([Parallel profiles](#v2-parallel-profiles)). |
| `host_error:composition_disagreement` | Non-unanimous outcome under `parallel/unanimous` ([Parallel profiles](#v2-parallel-profiles)). |
| `host_error:approval_resolver_failed` | The resolver raised or timed out. |
| `host_error:approval_unresolved` | The resolver returned `unresolved`. |
| `host_error:approval_identity_mismatch` | The resolution's `context_identity` violated the echo rule ([Approval seam](#v2-approval-seam)). |
| `host_error:adapter_unsupported` | The host adapter cannot emit this interception point. |
| `host_error:no_interceptor` | An `enforce`-mode emission with zero registered interceptors ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)). |
| `host_error:streaming_unsupported` | The host cannot satisfy [Streaming and parallel tool calls](#v2-streaming-and-parallel-tool-calls) for a streaming response. |

Removed relative to earlier drafts: `host_error:approval_resolver_missing`
(a liftable deny with no resolver is simply enforced as a deny, [Approval seam](#v2-approval-seam)) and
`host_error:approval_action_mismatch` (renamed to
`approval_identity_mismatch`).

The machine-readable inventory is the `HostErrorReason` schema
(`spec/draft/schema/generated/HostErrorReason.json`).

<a id="v2-reserved-warnings"></a>

#### Reserved warnings

A host MUST use the following warning `reason` values, and only these,
when it synthesizes a warning on a verdict it substitutes. An
interceptor MUST NOT emit a warning `reason` beginning with
`host_warning:`; a host that receives one treats the verdict as
`host_error:verdict_invalid` ([HooksResponse](#v2-hooksresponse)).

| Reason | Cause |
| --- | --- |
| `host_warning:control_failed` | A registration whose `on_error` is `continue` failed (raised, timed out or returned an invalid verdict); the host substituted an allow in its slot and continued ([Failure posture: on_error](#v2-failure-posture-on-error)). The message names the binding and the `host_error:*` reason. |

The machine-readable inventory is the `HostWarningReason` schema
(`spec/draft/schema/generated/HostWarningReason.json`).

<a id="v2-streaming-and-parallel-tool-calls"></a>

### Streaming and parallel tool calls

[Pure Specification]

<a id="v2-streaming-model-responses"></a>

#### Streaming model responses

A host that streams model output MUST assemble the complete response before
emitting `post_model_call`. A host that cannot assemble MUST emit
`post_model_call` with `response.finish_reason: "stream_incomplete"` and a
`deny` self-verdict with `host_error:streaming_unsupported`, and MUST NOT
incorporate the partial response.

Assembly that fails because the model call itself errored is an
errored model call, not this shape: there is no complete response to
evaluate, the host handles the failure as it handles any errored
action — nothing partial egresses or persists ([Post-action block semantics](#v2-post-action-block-semantics)) — and
`post_model_call` is not the vehicle for reporting the provider's
error. The `stream_incomplete` shape above is for a host that cannot
buffer the stream it received.

**Exception — incremental mediation.** A host that declares
`buffered_output: false` ([Streaming to the caller](#v2-streaming-to-the-caller), [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results)) MAY instead evaluate the
stream incrementally, emitting `post_model_call` more than once per
response, each emission over an assembled prefix or window of it,
provided it satisfies a bounded-exposure accounting discipline:

1. no part of the response is released to the caller beyond the
   declared exposure bound ahead of a verdict covering it;
2. a `deny` terminates the stream and withholds everything not yet
   released, including content an earlier emission permitted;
3. content that no emission evaluated MUST fail closed at end of
   stream with `host_error:streaming_unsupported` rather than settle
   clean — the same failure mode as the non-assembling host above;
4. durable incorporation ([Post-action block semantics](#v2-post-action-block-semantics)) is gated by the same discipline as
   release: content withheld at termination — including content an
   earlier emission permitted but the host had not yet released — or
   that no emission evaluated MUST NOT be persisted.

Each such emission is an ordinary `post_model_call` under [HooksRequest](#v2-hooksrequest)–[Interceptor contract and composition](#v2-interceptor-contract-and-composition); the
discipline governs what the host does with the verdicts, not the
emission contract.

Buffering, selection of evaluated prefixes or windows, and release
accounting are host concerns. The host can delegate that
work to a local helper or a remote service used by an interceptor ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)).
Outside the CTK's scripted streams, the chunks in which the host receives
the model stream need not coincide with evaluation boundaries. The CTK
uses one evaluated segment per mock chunk (`conformance/HARNESS.md`,
"Incremental mediation"). The host
still enforces the combined verdict and the declared exposure bound,
even when the interceptor, or the service it uses, runs independently of
the host's handling of the model stream. Watermarks, when used, belong to
that accounting discipline. They are not additional `Verdict` fields,
and this specification defines no streaming transport.

ACS §18.1 ("Incremental stream mediation",
[agent-control-spec v0.4.0-alpha.4](https://github.com/responsibleai/agent-control-spec/blob/v0.4.0-alpha.4/spec/SPECIFICATION.md#181-incremental-stream-mediation))
is one implementation of such a discipline. The CTK carries a vector
part for this exception, `streaming/incremental`
(`AH-CTK-110`–`AH-CTK-113`), exercising the four items above against a
chunked mock stream (`conformance/HARNESS.md`, "Incremental
mediation"). The part is gated on the `incremental_output` capability:
a host that mediates incrementally declares it and runs the part; a
buffering host (`buffered_output: true`, the default) does not declare
it and skips, so the vectors are additive to every existing surface.
The declaration and claim remain the visible statement of the posture
([Streaming to the caller](#v2-streaming-to-the-caller), [Claims](#v2-claims)); the CTK still cannot exercise real streaming egress,
only the accounting discipline over mocked I/O.

<a id="v2-streaming-to-the-caller"></a>

#### Streaming to the caller

A host that streams output to its caller MUST buffer the stream and
MUST NOT release any part of it to the caller until the `output`
emission's combined verdict permits, UNLESS the host declares the
capability `buffered_output: false` in its conformance surface ([Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results)).

For this section the *caller* is any consumer outside the host's
enforcement boundary — host-registered observers, callbacks, and
preview channels included — not only the far end of the connection.
The content released once the verdict permits MUST be the verdicted
content (the transformed value when the combined verdict is
`transform`); a host MUST NOT rewrite content between the verdict and
its release.

A host declaring `buffered_output: false` remains conformant, but a
`deny` at `output` then cannot retract content already streamed; the
declaration makes that limitation visible in the conformance claim
([Claims](#v2-claims)) rather than leaving it implied. The CTK drives hosts with
mocked I/O and therefore cannot exercise streaming egress; this
capability is declaration-only.

A host that additionally mediates incrementally under the [Streaming model responses](#v2-streaming-model-responses)
exception MUST state its exposure bound in the declaration: which
content can reach the caller ahead of the verdict covering it, and how
much (e.g. "none — release is watermark-gated" or "each chunk egresses
on arrival; evaluation runs behind the stream").

<a id="v2-parallel-tool-calls"></a>

#### Parallel tool calls

When a model response carries N tool calls, the host MAY invoke the
tools concurrently. The contract is per tool call, not per batch:

1. Each tool call MUST be bracketed by its own
   `pre_tool_call`/`post_tool_call` pair sharing one distinct
   `tool_call.id`; the tool MUST NOT start before its `pre_tool_call`
   composition completes and `post_tool_call` MUST NOT be emitted
   before the tool returns.
2. Emissions belonging to *different* tool calls MAY proceed
   concurrently and MAY interleave. Within a single emission the
   declared composition profile ([Interceptor contract and composition](#v2-interceptor-contract-and-composition)) governs dispatch; a sequential
   profile's fold remains strictly sequential.
   within a session. A stateful interceptor (rate limiter, budget
   counter) owns its own synchronization; the host does not serialize
   emissions on its behalf.

<a id="v2-resource-bounds"></a>

#### Resource bounds

[Default Implementation]

Hook input/output content, `messages`, and tool results carry untrusted model/tool
output, and each emission canonicalizes, hashes, and deep-copies them
per interceptor. Hosts SHOULD bound both dimensions before emission and
fail closed (`host_error:context_invalid`) on breach:

- **Serialized context size** — RECOMMENDED default: 5 MiB.
- **Nesting depth** — RECOMMENDED default: 128 levels. The shipped
  SDKs enforce this default on the `jcs-sha256` identity path (a
  deeper in-memory context is denied rather than overflowing the
  canonicalizer's stack; JSON-text funnels inherit the same bound from
  the parser's recursion limit).

These are operational defaults, not conformance-gated limits; a host
that declares different bounds remains conformant (the CTK cannot pin
host-tunable values). What is normative is the failure mode: breach of
whatever size or depth limit the host or the shipped core enforces
MUST yield `deny` with `host_error:context_invalid`, and MUST NOT
crash the process or silently truncate the context.

<a id="v2-conformance"></a>

## Conformance

<a id="v2-single-level-declared-surface-reported-results"></a>

### Single level, declared surface, reported results

There are no conformance tiers, levels, or baseline profiles. A host
**declares** its surface:

- its capability subset ([Capability subsetting](#v2-capability-subsetting)), including value-domain capabilities
  the CTK defines (e.g. `int64_json`: the language can observe a JSON
  integer beyond ±(2⁵³−1) without rounding — JavaScript hosts cannot)
  and the egress capability `buffered_output` ([Streaming to the caller](#v2-streaming-to-the-caller); defaults to
  `true`, and `false` MUST be declared explicitly) with its companion
  `incremental_output` (declared by a host that mediates incrementally
  under the [Streaming model responses](#v2-streaming-model-responses) exception; gates the `streaming/incremental`
  vectors),
- the composition profiles and knob values it supports ([Composition profiles](#v2-composition-profiles)),
- its identity provider ([Identity provider](#v2-identity-provider)),
- its posture where this specification permits two behaviors:
  `tool_seam_host_error: continue | terminate` (default `continue`) —
  whether a `host_error:*` deny at `pre_tool_call`/`post_tool_call`
  continues the agent loop per [Block propagation](#v2-block-propagation)'s continue rule or terminates the
  turn under [Block propagation](#v2-block-propagation)'s "unless the host's own semantics terminate the
  turn" clause. The CTK resolves posture-conditional expectations
  against this declaration, so each declared surface is tested against
  a single expected outcome,
- its failure posture ([Failure posture: on_error](#v2-failure-posture-on-error)): whether any binding or registration it
  runs under has `on_error: continue`, by binding or through the
  document default. This is not a harness-declared posture the CTK
  resolves against; the vectors that exercise `continue` set it
  through the host declaration document they carry, so each vector
  stays single-valued.

A host MAY present this surface as a host declaration document
([Host declaration document](#v2-host-declaration-document)) with an explicit `surface` block; the CTK then assesses the run
against the resolved document ([Declaration conformance](#v2-declaration-conformance)).

A host is **conformant** when it passes 100% of the CTK vectors
applicable to its declaration. The CTK emits a **conformance report**
that enumerates, per declared part (each profile, each knob value, the
approval seam, the identity provider, `evaluate_only`, the fail-closed
rules of [Failure handling](#v2-failure-handling) and [Interceptor contract and composition](#v2-interceptor-contract-and-composition), the [Failure posture: on_error](#v2-failure-posture-on-error) `continue` substitution), which vectors ran and whether they passed,
so a claim communicates *what was exercised*, not a tier name.

Partial adapters under development can run vector subsets locally but
MUST NOT claim conformance. Populating optional ([Required core](#v2-required-core)–[Hook request fields](#v2-hook-request-fields)) fields where the
framework has the data is a SHOULD and is not conformance-gated.

<a id="v2-ctk"></a>

### CTK

The Conformance Test Kit under `conformance/` is the normative test of [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results).
A host claims conformance by:

1. Implementing the `Harness` interface in at least one SDK language
   (`conformance/HARNESS.md`).
2. Declaring its surface per [Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results).
3. Passing 100% of non-skipped vectors and attaching the report.

Vectors are language-agnostic JSON under `conformance/draft/vectors/` validated by
`conformance/draft/schema/generated/vectors.schema.json`; vectors that exercise composition
carry the profile/knobs they apply to. The golden identity vectors
apply only when the declared provider is `jcs-sha256`. Per-language CTK
runners are provided under `sdk/<lang>/`.

<a id="v2-claims"></a>

### Claims

A conformance claim is the tuple
`(<framework>, <adapter-version>, agent-hooks/<spec-version>, <capabilities>, <profiles>, <identity-provider>, <sdk-lang>@<sdk-version>)`
plus the CTK report, recorded in `conformance/CLAIMS.md`. A claim with
a non-default posture ([Single level, declared surface, reported results](#v2-single-level-declared-surface-reported-results)) MUST state it (e.g.
`tool_seam_host_error: terminate`) — the report's passing vectors
attest that posture's outcomes, not the default's. A claim whose cited
declaration, or whose code registrations, set `on_error: continue` for
any binding MUST state `on_error: continue` and name the bindings, or
say "document default" when `configuration.failure.on_error` is
`continue`; the tuple is unchanged. A claim with
`identity_provider: null` MUST state that its approvals and records are
identity-unbound. A claim with `buffered_output: false` MUST state
that a `deny` at `output` cannot retract already-streamed content
([Streaming to the caller](#v2-streaming-to-the-caller)), and, when the host mediates incrementally under the [Streaming model responses](#v2-streaming-model-responses)
exception, MUST state the exposure bound its accounting discipline
enforces ([Streaming to the caller](#v2-streaming-to-the-caller)) and MUST declare `incremental_output` so the
`streaming/incremental` vectors run against that discipline rather
than being skipped. A claim that cites a host declaration document ([Host declaration document](#v2-host-declaration-document))
MUST cite the file whose resolved surface the CTK run used, and that
document MUST carry an explicit `surface`; the [Claims](#v2-claims) tuple is
unchanged.

<a id="v2-security-considerations"></a>

## Security considerations

This section is informative, except that statements using RFC 2119
keywords in all capitals ([Key words](#v2-key-words)) are normative. The trust boundary
itself is normative in [Trust model and non-goals](#v2-trust-model-and-non-goals): agent-hooks is not a security boundary,
does not sandbox, does not claim complete mediation, and conformance is
not a certification. The companion threat model with
threat→mitigation→test traceability is `docs/THREAT-MODEL.md`.

- An interceptor receives the full [`HooksRequest`](REFERENCE.md#agenthooks-hooksrequest),
  which may contain user PII, secrets in
  tool arguments, or model output. Hosts SHOULD redact known-sensitive fields
  before constructing it when the interceptor's trust level does not
  warrant raw access, and SHOULD document any redaction in
  `extensions.<host>.redacted: ["<field-path>", ...]`, using the host-documented
  notation described in [Approval seam](#v2-approval-seam). These redaction descriptions do not select
  transform locations; transforms replace only the member fixed by the hook.
- `evidence.verification_pointers` are URIs a host MUST NOT dereference
  automatically; doing so is an SSRF vector.
- A `transform` verdict replaces a complete hook member the agent will act on.
  Replacement payloads may contain secrets and MUST NOT be copied into
  interception records ([The interception record](#v2-the-interception-record)); response extensions are also excluded from
  those records ([Response Extensions](#v2-response-extensions)).
  Hosts SHOULD
  authenticate interceptors and SHOULD log every applied transform with both
  `input_identity` and `enforced_identity`.
- Composition profiles change which controls observe which content. In
  `sequential/first_deny` with `on_approval: "stop"`, interceptors after
  the escalating one never run — mitigate by registering must-run
  controls first, or by choosing `sequential/run_all` or a parallel
  profile. A malicious interceptor can blind its successors via
  transform in any sequential profile; parallel profiles remove that
  vector at the cost of transform chaining.
- With `identity_provider: null`, approvals are bound only by
  request/response correlation, not content: an approval says "this
  request event", not "these bytes". Deployments whose approvers or
  auditors rely on content binding should keep `jcs-sha256` (or a
  content-derived custom provider).
- `jcs-sha256` identities are unsalted deterministic hashes of the
  required+conditional projection: anyone holding a candidate context
  can confirm whether it produced a recorded identity, and hashes of
  personal data generally remain personal data under GDPR-style
  regimes. Deployments needing non-linkable records should use a keyed
  custom provider via the [Identity provider](#v2-identity-provider) seam (see docs/THREAT-MODEL.md TM-24).
- `evaluate_only` mode MUST NOT be presented to downstream systems as
  enforcement; doing so is a compliance hazard.
- A host declaration document ([Host declaration document](#v2-host-declaration-document)) is host configuration at host
  trust, equal to code. It selects among behaviours the code already
  has; a binding `kind` is a key into code the host loaded, never code
  the file brought, and the loader follows no reference, include or
  expansion. The loader does not make an untrusted file safe to load.
  The host decides where it reads from; a managed-settings channel
  keeps that decision with the administrator, and a load log of the
  specification version, document `id` and `jcs-sha256` digest lets an
  operator match a running host to a pushed document.
- `on_error: continue` ([Failure posture: on_error](#v2-failure-posture-on-error)) is a deliberate opening of the
  fail-closed default for one binding at a time. It lives in the
  declaration or the registration, under administrator control, never
  in a verdict or in host code's defaults. Every continuation is
  recorded (`substituted_for`, the `host_warning:control_failed`
  warning) and announced to the principal, and the posture appears in
  the host's claim ([Claims](#v2-claims)). A control that fails often under
  `continue` is an outage of that control, visible as a count of
  `substituted_for` entries, not a silent bypass.

<a id="v2-references"></a>

## References

- [RFC 2119] Key words for use in RFCs to Indicate Requirement Levels.
- [RFC 8174] Ambiguity of Uppercase vs Lowercase in RFC 2119 Key Words.
- [RFC 8259] The JavaScript Object Notation (JSON) Data Interchange Format.
- [RFC 3339] Date and Time on the Internet: Timestamps.
- [RFC 7493] The I-JSON Message Format.
- [RFC 8785] JSON Canonicalization Scheme (JCS).
- Agent Control Specification v0.3.1-beta.
  <https://github.com/microsoft/agent-governance-toolkit> (`agent-policy-spec/policy-engine/spec/SPECIFICATION.md`).
- AGT-SNAPSHOT-1.0 (informative; private provenance — an internal
  profile document of the Agent Governance Toolkit, cited for
  historical derivation only; no normative statement in this
  specification depends on it).
