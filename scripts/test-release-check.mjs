// Copyright (c) Microsoft. All rights reserved.

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtemp, mkdir, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import { compareContracts, checkContracts, checkSource } from "../sdk/csharp/scripts/check-release.mjs";
import { contracts, sourceFile, typespecInputHash } from "../sdk/csharp/scripts/source.mjs";
import { checkConformance } from "../conformance/scripts/check-release.mjs";
import { releaseCheck } from "./release-check.mjs";

test("contract comparison uses committed HEAD and rejects changed, missing and extra files", async () => {
  const root = await mkdtemp(join(tmpdir(), "agent-hooks-release-test-"));
  const committed = join(root, "sdk/csharp/src/AgentHooks.Contracts/Generated/Draft");
  const output = join(root, "output");
  const git = (...args) => {
    const result = spawnSync("git", args, { cwd: root, encoding: "utf-8" });
    assert.equal(result.status, 0, result.stderr);
  };
  try {
    await mkdir(committed, { recursive: true });
    await mkdir(output);
    await writeFile(join(committed, "Models.g.cs"), "original\n");
    git("init", "--quiet");
    git("-c", "core.autocrlf=false", "add", "sdk");
    git("-c", "user.name=Test", "-c", "user.email=test@example.com", "commit", "--quiet", "-m", "baseline");
    await writeFile(join(output, "Models.g.cs"), "original\n");
    await compareContracts(root, output);
    await writeFile(join(output, "Models.g.cs"), "changed\n");
    await writeFile(join(committed, "Models.g.cs"), "changed\n");
    git("add", "sdk");
    await assert.rejects(compareContracts(root, output), /contract drift/);
    await rm(join(output, "Models.g.cs"));
    await assert.rejects(compareContracts(root, output), /file set differs/);
    await writeFile(join(output, "Models.g.cs"), "original\n");
    await writeFile(join(output, "Extra.g.cs"), "extra\n");
    await assert.rejects(compareContracts(root, output), /file set differs/);
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});

test("conformance selects the requested version and fails incomplete or empty existing suites", async () => {
  const root = await mkdtemp(join(tmpdir(), "agent-hooks-conformance-test-"));
  const calls = [];
  const pnpm = (...args) => calls.push(args);
  const run = (...args) => calls.push(args);
  try {
    checkConformance(root, "0.2", pnpm, run);
    assert.equal(calls.length, 0);
    const suite = join(root, "conformance/0.2");
    await mkdir(suite, { recursive: true });
    assert.throws(() => checkConformance(root, "0.2", pnpm, run), /Incomplete/);
    await writeFile(join(suite, "vectors.schema.json"), "{}");
    await mkdir(join(suite, "vectors"));
    assert.throws(() => checkConformance(root, "0.2", pnpm, run), /No vectors/);
    await writeFile(join(suite, "vectors/AH-CTK-001.json"), "{}");
    const schemas = join(root, "spec/0.2/schema/generated");
    await mkdir(schemas, { recursive: true });
    await writeFile(join(schemas, "Model.json"), "{}");
    checkConformance(root, "0.2", pnpm, run);
    assert.ok(calls[0].includes("conformance/0.2/vectors/AH-CTK-*.json"));
    assert.deepEqual(calls[1][2], {
      AGENT_HOOKS_CONFORMANCE_VERSION: "0.2",
      AGENT_HOOKS_CONFORMANCE_STRICT: "1",
    });
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});

test("provenance check requires the committed TypeSpec input hash for the version", async () => {
  const root = await mkdtemp(join(tmpdir(), "agent-hooks-source-hash-test-"));
  const git = (...args) => {
    const result = spawnSync("git", args, { cwd: root, encoding: "utf-8" });
    assert.equal(result.status, 0, result.stderr);
  };
  try {
    const spec = join(root, "spec/0.2/schema/src");
    await mkdir(spec, { recursive: true });
    await writeFile(join(root, "spec/0.2/main.tsp"), "import \"./schema/src/a.tsp\";\n");
    await writeFile(join(spec, "a.tsp"), "model A {}\n");
    const committed = join(root, contracts);
    await mkdir(committed, { recursive: true });
    git("init", "--quiet");
    await assert.rejects(checkSource(root, "0.2"), /No readable committed/);
    const inputHash = await typespecInputHash(root, "0.2");
    await writeFile(join(committed, sourceFile), JSON.stringify({ spec: "draft", sourceRevision: "x", typespecInputHash: inputHash }));
    git("add", ".");
    git("-c", "user.name=Test", "-c", "user.email=test@example.com", "commit", "--quiet", "-m", "baseline");
    await checkSource(root, "0.2");
    await writeFile(join(spec, "a.tsp"), "model A { b: string }\n");
    await assert.rejects(checkSource(root, "0.2"), /Regenerate and commit/);
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});

test("invalid versions and bundles without TypeSpec cannot succeed", async () => {
  await assert.rejects(releaseCheck("../draft"), /Usage/);
  await assert.rejects(releaseCheck("01.2"), /Usage/);
  await assert.rejects(releaseCheck(undefined), /Usage/);
  const root = await mkdtemp(join(tmpdir(), "agent-hooks-source-test-"));
  try {
    await assert.rejects(checkContracts(root, "0.1"), /no TypeSpec entry point/);
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});
