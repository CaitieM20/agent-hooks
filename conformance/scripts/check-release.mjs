// Copyright (c) Microsoft. All rights reserved.

import { existsSync, readdirSync } from "node:fs";
import { join } from "node:path";

export function checkConformance(root, version, pnpm, run) {
  const suite = join(root, "conformance", version);
  if (!existsSync(suite)) {
    console.log(`No conformance suite exists for spec/${version}.`);
    return;
  }
  const schema = join(suite, "vectors.schema.json");
  const vectors = join(suite, "vectors");
  if (!existsSync(schema) || !existsSync(vectors)) throw new Error(`Incomplete conformance/${version} suite.`);
  const files = readdirSync(vectors).filter(name => /^AH-CTK-.*\.json$/.test(name)).sort();
  if (files.length === 0) throw new Error(`No vectors found in conformance/${version}.`);
  const schemas = join(root, "spec", version, "schema", "generated");
  const refs = readdirSync(schemas).filter(name => name.endsWith(".json")).sort();
  if (refs.length === 0) throw new Error(`No generated schemas found for spec/${version}.`);
  pnpm("exec", "ajv", "validate", "--spec=draft2020", "-c", "ajv-formats",
    "-s", `conformance/${version}/vectors.schema.json`,
    `-r=spec/${version}/schema/generated/*.json`, "-d", `conformance/${version}/vectors/AH-CTK-*.json`);
  run("dotnet", ["test", "sdk/csharp/test/AgentHooks.Tests", "--no-build", "--nologo",
    "--filter", "FullyQualifiedName~AgentHooks.Tests.ConformanceTests"], {
    AGENT_HOOKS_CONFORMANCE_VERSION: version,
    AGENT_HOOKS_CONFORMANCE_STRICT: "1",
  });
}
