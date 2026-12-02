// Copyright (c) Microsoft. All rights reserved.

import { spawnSync } from "node:child_process";
import { mkdtemp, readdir, readFile, rm, stat } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { compile, NodeHost } from "@typespec/compiler";
import { contracts, sourceFile, typespecInputHash } from "./source.mjs";

function git(root, ...args) {
  const result = spawnSync("git", args, { cwd: root, maxBuffer: 16 * 1024 * 1024 });
  if (result.error) throw result.error;
  if (result.status !== 0) throw new Error(`git ${args.join(" ")} failed: ${result.stderr}`);
  return result.stdout;
}

export async function compareContracts(root, output) {
  const expected = git(root, "ls-tree", "-r", "--name-only", "HEAD", "--", contracts)
    .toString().trim().split("\n").filter(Boolean)
    .filter(path => path !== `${contracts}/${sourceFile}`);
  if (expected.length === 0) throw new Error("No committed C# contracts found in HEAD.");
  const actual = await readdir(output, { recursive: true, withFileTypes: true });
  const files = actual.filter(entry => entry.isFile())
    .map(entry => join(entry.parentPath, entry.name).slice(output.length + 1).replaceAll("\\", "/")).sort();
  const names = expected.map(path => path.slice(contracts.length + 1)).sort();
  if (JSON.stringify(files) !== JSON.stringify(names)) {
    throw new Error(`C# contract file set differs from HEAD.\nCommitted: ${names.join(", ")}\nGenerated: ${files.join(", ")}`);
  }
  for (const path of expected) {
    const generated = await readFile(join(output, path.slice(contracts.length + 1)));
    if (!generated.equals(git(root, "show", `HEAD:${path}`))) {
      throw new Error(`C# contract drift: ${path}. Update and commit the matching SDK contracts before release.`);
    }
  }
  console.log(`${expected.length} C# contracts match HEAD byte-for-byte.`);
}

/** The committed .source.json must record this version's TypeSpec input. */
export async function checkSource(root, version) {
  let source;
  try {
    source = JSON.parse(git(root, "show", `HEAD:${contracts}/${sourceFile}`).toString());
  } catch (error) {
    throw new Error(`No readable committed ${contracts}/${sourceFile}; run pnpm generate:sdk:csharp and commit it. (${error.message})`);
  }
  const expected = await typespecInputHash(root, version);
  if (source.typespecInputHash !== expected) {
    throw new Error(`${sourceFile} records ${source.typespecInputHash} (spec/${source.spec}), but the spec/${version} TypeSpec input is ${expected}. Regenerate and commit the SDK contracts before release.`);
  }
  console.log(`${sourceFile} matches the spec/${version} TypeSpec input (generated at ${source.sourceRevision}).`);
}

export async function checkContracts(root, version) {
  const entrypoint = join(root, "spec", version, "main.tsp");
  try {
    if (!(await stat(entrypoint)).isFile()) throw new Error(`${entrypoint} is not a file.`);
  } catch (error) {
    if (error.code !== "ENOENT") throw error;
    throw new Error(`spec/${version} has no TypeSpec entry point; C# regeneration is unsupported (including frozen 0.1).`);
  }
  const output = await mkdtemp(join(tmpdir(), "agent-hooks-csharp-release-"));
  try {
    const emitter = fileURLToPath(import.meta.resolve("@agent-hooks/emitter-csharp"));
    const program = await compile(NodeHost, entrypoint, {
      emit: [emitter],
      options: { "@agent-hooks/emitter-csharp": { "emitter-output-dir": output } },
    });
    for (const diagnostic of program.diagnostics) console.error(`${diagnostic.severity}: ${diagnostic.code}: ${diagnostic.message}`);
    if (program.hasError()) throw new Error(`C# generation failed for spec/${version}.`);
    await compareContracts(root, output);
    await checkSource(root, version);
  } finally {
    await rm(output, { recursive: true, force: true });
  }
}
