# TypeSpec emitters

Each folder is a TypeSpec emitter that generates one language's contracts from
`spec/draft`.

An emitter in `emitters/<lang>/`:

- is a private package named `@agent-hooks/emitter-<lang>` with a `build` script;
- is a `workspace:*` devDependency of its SDK's generation package;
- is listed in an SDK-owned `tspconfig.yaml` with its own `emitter-output-dir`;
- clears its output directory before writing;
- writes formatted output using Node.js only.

```yaml
emit:
  - "@agent-hooks/emitter-<lang>"
options:
  "@agent-hooks/emitter-<lang>":
    emitter-output-dir: "{project-root}/<generated-dir>"
```

For C#, run `pnpm generate:sdk:csharp` and commit the output with the SDK
implementation update. `sdk/csharp/tspconfig.yaml` consumes the draft TypeSpec
source; `spec/draft/tspconfig.yaml` emits only spec-owned JSON Schemas.
`pnpm generate` runs both generators for local convenience. Required spec
drift CI does not regenerate C# contracts; .NET CI builds committed contracts.
Released bundles currently do not emit C# contracts.
