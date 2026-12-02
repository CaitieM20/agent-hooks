// Copyright (c) Microsoft. All rights reserved.

import { spawnSync } from "node:child_process";
import { fileURLToPath } from "node:url";
import { checkContracts } from "../sdk/csharp/scripts/check-release.mjs";
import { checkConformance } from "../conformance/scripts/check-release.mjs";

const root = fileURLToPath(new URL("../", import.meta.url));

export function run(command, args, env = {}) {
  const result = spawnSync(command, args, {
    cwd: root,
    stdio: "inherit",
    env: { ...process.env, ...env },
  });
  if (result.error) throw result.error;
  if (result.status !== 0) throw new Error(`${command} ${args.join(" ")} failed (${result.signal ?? result.status})`);
}

export async function releaseCheck(version) {
  if (!/^(draft|(0|[1-9][0-9]*)\.(0|[1-9][0-9]*))$/.test(version ?? "")) {
    throw new Error("Usage: pnpm release:check <MAJOR.MINOR|draft>");
  }
  const executable = process.env.npm_execpath;
  if (!executable) throw new Error("Run this script through pnpm release:check.");
  const pnpm = (...args) => executable.endsWith(".js") || executable.endsWith(".cjs")
    ? run(process.execPath, [executable, ...args])
    : run(executable, args);

  pnpm("--filter", "@agent-hooks/emitter-csharp", "run", "build");
  await checkContracts(root, version);
  run("dotnet", ["build", "sdk/csharp", "-warnaserror"]);
  run("dotnet", ["test", "sdk/csharp/test/AgentHooks.Tests", "--no-build", "--nologo"]);
  checkConformance(root, version, pnpm, run);
  console.log(`Release check passed for spec/${version}.`);
}

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  try {
    if (process.argv.length !== 3) throw new Error("Usage: pnpm release:check <MAJOR.MINOR|draft>");
    await releaseCheck(process.argv[2]);
  } catch (error) {
    console.error(`Release check failed: ${error.message}`);
    process.exitCode = 1;
  }
}
