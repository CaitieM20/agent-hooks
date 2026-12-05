# Vector Schema
The draft vector schema is defined by the TypeSpec source in `src/vectors.tsp`.
Generate the schema file by running the following command at the repository root:

```sh
pnpm generate
```

When making changes commit both the source and the generated schema files.

`conformance/draft/main.tsp` and `tspconfig.yaml` use the same native
`@typespec/json-schema` emitter as `spec/draft/`, but compile independently
and emit no SDK contracts. 

The root model's escaped name, `vectors.schema`,
keeps the output filename and the draft schema identity (`$id`). Only that root uses
`@jsonSchema`; helper types remain in its `$defs`. To regenerate this schema
alone, run `pnpm exec tsp compile conformance/draft`.

Interceptor `return` values are complete response envelopes (`verdict` plus
optional `extensions`), validated against the generated hook response schema
selected by `at`. A `return_invalid: true` marker instead requires an invalid
response. Approval `resolve.verdict` values reference the allow/deny definitions
in the generated `ApprovalResolution.json`; `verdict_invalid: true` requires a
verdict outside both shapes. These references use the actual draft spec schemas,
not copies of their contracts.

After regenerating, test the schema's per-hook, negative-marker, and redaction
rules from the repository root with:

```sh
node --test conformance/scripts/vector-schema.test.mjs
```

The test uses only `ajv` and `ajv-formats` from the root workspace and runs in
the required `schema-lint` CI job.
