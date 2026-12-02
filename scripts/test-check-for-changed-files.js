// Copyright (c) Microsoft. All rights reserved.

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, mkdirSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { test } from "node:test";

const script = fileURLToPath(new URL("./check-for-changed-files.js", import.meta.url));

test("scoped drift ignores SDK edits but catches changed, deleted and untracked spec output", () => {
  const cwd = mkdtempSync(join(tmpdir(), "agent-hooks-drift-"));
  const git = (...args) => {
    const result = spawnSync("git", args, { cwd, encoding: "utf-8" });
    assert.equal(result.status, 0, result.stderr);
  };
  const check = (...paths) => spawnSync(process.execPath, [script, ...paths], { cwd });
  try {
    git("init", "--quiet");
    mkdirSync(join(cwd, "spec"));
    mkdirSync(join(cwd, "sdk"));
    writeFileSync(join(cwd, "spec", "schema.json"), "{}\n");
    writeFileSync(join(cwd, "sdk", "contract.cs"), "original\n");
    git("add", ".");
    git("-c", "user.name=Test", "-c", "user.email=test@example.com", "commit", "--quiet", "-m", "baseline");
    assert.equal(check("spec").status, 0);
    writeFileSync(join(cwd, "sdk", "contract.cs"), "updated\n");
    assert.equal(check("spec").status, 0);
    assert.equal(check().status, 1);
    writeFileSync(join(cwd, "spec", "schema.json"), "{\"changed\":true}\n");
    assert.equal(check("spec").status, 1);
    rmSync(join(cwd, "spec", "schema.json"));
    assert.equal(check("spec").status, 1);
    writeFileSync(join(cwd, "spec", "schema.json"), "{}\n");
    writeFileSync(join(cwd, "spec", "new.json"), "{}\n");
    assert.equal(check("spec").status, 1);
  } finally {
    rmSync(cwd, { recursive: true, force: true });
  }
});
