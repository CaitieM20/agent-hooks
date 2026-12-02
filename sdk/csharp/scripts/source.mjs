// Copyright (c) Microsoft. All rights reserved.

// Records where the committed C# contracts came from: the spec version, the
// repository revision they were generated at, and a hash of the TypeSpec input.

import { spawnSync } from "node:child_process";
import { createHash } from "node:crypto";
import { cp, readdir, readFile, rm, writeFile } from "node:fs/promises";
import { join, relative } from "node:path";
import { fileURLToPath } from "node:url";

export const contracts = "sdk/csharp/src/AgentHooks.Contracts/Generated/Draft";
export const sourceFile = ".source.json";
export const schemasDir = "Schemas";

/** Copies spec/<version>'s generated JSON Schemas into `output` (the SDK by default); the SDK embeds this copy. */
export async function writeSchemas(root, version = "draft", output = join(root, contracts)) {
  const target = join(output, schemasDir);
  await rm(target, { recursive: true, force: true });
  await cp(join(root, "spec", version, "schema", "generated"), target, { recursive: true });
}

/** sha256 over every .tsp file under spec/<version>, by relative path, with line endings normalized. */
export async function typespecInputHash(root, version) {
  const dir = join(root, "spec", version);
  const entries = await readdir(dir, { recursive: true, withFileTypes: true });
  const files = entries
    .filter(entry => entry.isFile() && entry.name.endsWith(".tsp"))
    .map(entry => join(entry.parentPath, entry.name))
    .filter(path => !relative(dir, path).split(/[\\/]/).includes("node_modules"))
    .map(path => ({ path, name: relative(dir, path).replaceAll("\\", "/") }))
    .sort((a, b) => (a.name < b.name ? -1 : a.name > b.name ? 1 : 0));
  if (files.length === 0) throw new Error(`spec/${version} has no TypeSpec input.`);
  const hash = createHash("sha256");
  for (const { path, name } of files) {
    const content = (await readFile(path, "utf-8")).replaceAll("\r\n", "\n");
    hash.update(`${name}\0${Buffer.byteLength(content)}\0${content}`);
  }
  return `sha256:${hash.digest("hex")}`;
}

export async function readSource(root) {
  try {
    return JSON.parse(await readFile(join(root, contracts, sourceFile), "utf-8"));
  } catch (error) {
    if (error.code === "ENOENT") return undefined;
    throw error;
  }
}

/** Rewrites .source.json only when the TypeSpec input changed, so regeneration stays idempotent. */
export async function writeSource(root, version = "draft", existing) {
  const inputHash = await typespecInputHash(root, version);
  if (existing?.spec === version && existing?.typespecInputHash === inputHash) {
    await writeFile(join(root, contracts, sourceFile), `${JSON.stringify(existing, null, 2)}\n`);
    return existing;
  }
  const git = spawnSync("git", ["rev-parse", "HEAD"], { cwd: root, encoding: "utf-8" });
  if (git.error) throw git.error;
  if (git.status !== 0) throw new Error(`git rev-parse HEAD failed: ${git.stderr}`);
  const source = { spec: version, sourceRevision: git.stdout.trim(), typespecInputHash: inputHash };
  await writeFile(join(root, contracts, sourceFile), `${JSON.stringify(source, null, 2)}\n`);
  return source;
}

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  const root = fileURLToPath(new URL("../../../", import.meta.url));
  // tsp compile clears the output directory, so read the previous provenance first.
  const previous = await readSource(root);
  const tsp = spawnSync("tsp", ["compile", "."], { cwd: join(root, "sdk", "csharp"), stdio: "inherit", shell: true });
  if (tsp.error) throw tsp.error;
  if (tsp.status !== 0) process.exit(tsp.status ?? 1);
  await writeSchemas(root);
  const source = await writeSource(root, "draft", previous);
  console.log(`C# contracts generated from spec/${source.spec} (${source.typespecInputHash}).`);
}
