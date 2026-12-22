import assert from 'node:assert/strict';
import test from 'node:test';
import { checkDraftV2, readDraftV2 } from './check-draft-v2.mjs';

const draft = readDraftV2();
const check = changes => checkDraftV2({ ...draft, ...changes }).errors.join('\n');

test('the checked-in draft maps all baseline text without differences', () => {
  assert.equal(check({}), '');
});

test('detects an omitted baseline mapping even when its text has no RFC keyword', () => {
  const row = draft.ledger.match(/^\| AH-\d+ \| .*\| \[agent_startup-timing\].*\| Preserved block \| - \|$/m)?.[0];
  assert.ok(row);
  assert.match(check({ ledger: draft.ledger.replace(row, '') }), /Unmapped original line/);
});

test('detects changed normative force and a changed lifecycle constraint without keywords', () => {
  assert.match(check({ v2: draft.v2.replace('a host MUST NOT emit', 'a host MAY emit') }), /V2 wording or cross-reference changed/);
  assert.match(check({ v2: draft.v2.replace('Once, before the first `input`', 'Once, after the first `input`') }), /V2 wording or cross-reference changed/);
});

test('detects added normative text and changes to reviewed editorial text', () => {
  assert.match(check({ v2: draft.v2 + '\nA host is required to send a second response.\n' }), /Unmapped V2 line/);
  assert.match(check({ v2: draft.v2.replace('This is a proposed reorganization', 'This becomes a required reorganization') }), /editorial span .* changed/);
});

test('detects missing reference anchors and example fixtures', () => {
  const errors = check({
    reference: draft.reference.replace('id="agenthooks-hooksrequest"', 'id="changed"'),
    exists: path => !path.endsWith('AgentContext/agent-startup.json'),
  });
  assert.match(errors, /Missing generated reference anchor: #agenthooks-hooksrequest/);
  assert.match(errors, /Missing linked file: schema\/examples\/AgentContext\/agent-startup.json/);
});
