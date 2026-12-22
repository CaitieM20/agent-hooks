import { createHash } from 'node:crypto';
import { existsSync, readFileSync } from 'node:fs';
import { pathToFileURL } from 'node:url';

const draft = new URL('../draft/', import.meta.url);
const keyword = /\b(?:MUST\s+NOT|SHALL\s+NOT|SHOULD\s+NOT|MUST|REQUIRED|SHALL|SHOULD|RECOMMENDED|MAY|OPTIONAL)\b/g;
const requirement = /^\| (AH-\d+) \| \[(\d+)(?:-(\d+))?\]\(AGENT-HOOKS-DRAFT\.md#L(\d+)(?:-L(\d+))?\) \| \[([\w-]+)\]\(Agent-Hooks-Draft-V2\.md#\6\) (\d+)(?:-(\d+))? \| (Keyword convention|Keyword clauses|Preserved block|Fenced content|Table structure|Reference) \| ([\w ,'-]+) \|$/;
const alias = /^\| (\d+(?:\.\d+)*[a-z]?) \| \[([\w-]+)\]\(Agent-Hooks-Draft-V2\.md#\2\) \|$/;
const editorial = /^\| (\d+)(?:-(\d+))? \| `([0-9a-f]{64})` \|$/;
const heading = /^#{1,6} (.+)$/;
const anchor = /^<a id="([\w-]+)"><\/a>$/;
const normalize = text => text.replace(/\r\n/g, '\n');
const hash = text => createHash('sha256').update(text).digest('hex');
const terms = text => [...text.matchAll(keyword)].map(match => match[0].replace(/\s+/g, ' '));

export function checkDraftV2({ original, v2, ledger, reference, exists }) {
  const errors = [];
  original = normalize(original);
  const source = original.split('\n');
  const target = normalize(v2).split('\n');
  const manifest = normalize(ledger).split('\n');
  const aliases = new Map();
  const sections = new Map();
  const targets = new Map();
  const reviewedSource = new Set();
  const reviewedTarget = new Set();
  const ids = new Set();

  if (!manifest.includes(`Baseline SHA-256 (LF-normalized): \`${hash(original)}\``)) {
    errors.push('Original draft digest does not match the reviewed baseline.');
  }
  let current;
  for (const [index, line] of target.entries()) {
    const id = anchor.exec(line)?.[1];
    if (id) {
      if (sections.has(id)) errors.push(`Duplicate V2 anchor: ${id}`);
      const label = heading.exec(target[index + 2])?.[1]?.replaceAll('`', '');
      if (!label || target[index + 1] !== '') errors.push(`V2 anchor ${id} is not attached to a heading.`);
      sections.set(id, label);
      current = id;
    }
    targets.set(index + 1, current);
  }

  const sourceSections = new Set([...original.matchAll(/^#{2,5} (\d+(?:\.\d+)*[a-z]?)\.? /gm)].map(([, number]) => number));
  const tables = new Map([
    ['## Requirements and supporting text', requirement],
    ['## Original section references', alias],
    ['## V2 editorial additions', editorial],
  ]);
  const rows = new Map([...tables.values()].map(pattern => [pattern, []]));
  let table;
  for (const line of manifest) {
    if (line.startsWith('## ')) table = tables.get(line);
    if (!table || !line.startsWith('|') || /^\| (?:--- |ID \||Original section \||V2 lines \|)/.test(line)) continue;
    const match = table.exec(line);
    if (match) rows.get(table).push(match);
    else errors.push(`Malformed ledger row: ${line}`);
  }
  for (const [, number, id] of rows.get(alias)) {
    if (!sourceSections.has(number) || aliases.has(number)) errors.push(`Unexpected or duplicate alias for §${number}.`);
    if (!sections.has(id)) errors.push(`Unresolved section alias §${number}: #${id}.`);
    aliases.set(number, id);
  }
  for (const number of sourceSections) {
    if (!aliases.has(number)) errors.push(`Missing section alias for §${number}.`);
  }

  function cover(lines, seen, first, last, label) {
    const start = Number(first);
    const end = Number(last ?? first);
    if (start < 1 || end < start || end > lines.length) {
      errors.push(`${label}: invalid line span ${start}-${end}.`);
      return [];
    }
    for (let n = start; n <= end; n++) {
      if (seen.has(n)) errors.push(`${label}: line ${n} is mapped more than once.`);
      seen.add(n);
    }
    return lines.slice(start - 1, end);
  }

  for (const [, id, start, end, linkStart, linkEnd, section, from, to, kind, listed] of rows.get(requirement)) {
    if (ids.has(id) || id !== `AH-${start.padStart(4, '0')}`) errors.push(`Invalid or duplicate requirement ID: ${id}.`);
    ids.add(id);
    if (start !== linkStart || end !== linkEnd) errors.push(`${id}: original link points to a different span.`);
    const before = cover(source, reviewedSource, start, end, `${id} original`);
    const after = cover(target, reviewedTarget, from, to, `${id} V2`);
    if (!sections.has(section) || after.some((_, index) => targets.get(Number(from) + index) !== section)) {
      errors.push(`${id}: V2 span is not under #${section}.`);
    }
    const originalTerms = terms(before.join('\n'));
    if ((originalTerms.join(', ') || '-') !== listed) errors.push(`${id}: RFC keyword inventory mismatch.`);
    if ((kind === 'Keyword convention') !== before[0]?.startsWith('The key words MUST,')) {
      errors.push(`${id}: RFC keyword convention classification mismatch.`);
    }
    const expected = before.map(line => {
      if (Number(start) < 25 || /^```/.test(before[0])) return line.trimEnd();
      return line.trimEnd().replace(/(?<!ACS )§(\d+(?:\.\d+)*[a-z]?)/g, (text, number) => {
        const destination = aliases.get(number);
        const label = sections.get(destination);
        if (!label) {
          errors.push(`${id}: cannot resolve ${text}.`);
          return text;
        }
        return `[${label}](#${destination})`;
      });
    });
    if (expected.join('\n') !== after.join('\n')) errors.push(`${id}: V2 wording or cross-reference changed.`);
  }
  for (const [, from, to, digest] of rows.get(editorial)) {
    const block = cover(target, reviewedTarget, from, to, 'V2 editorial span').join('\n');
    if (hash(block) !== digest) errors.push(`V2 editorial span ${from}-${to ?? from} changed; review it before updating the ledger.`);
    if (terms(block).length) errors.push(`V2 editorial span ${from}-${to ?? from} contains an unmapped RFC keyword.`);
  }

  for (const [i, line] of source.entries()) {
    const n = i + 1;
    if (!line.trim() || reviewedSource.has(n)) continue;
    const structural = n === 1 || (n >= 25 && n <= 45) ||
      /^(?:#{2,5} \d|#### `|---$|\| `interception_point` \| Position in the agent loop|\| --- \| --- \| --- \| --- \|$)/.test(line);
    if (!structural || terms(line).length) errors.push(`Unmapped original line ${n}.`);
  }
  for (const [i, line] of target.entries()) {
    if (line.trim() && !reviewedTarget.has(i + 1)) errors.push(`Unmapped V2 line ${i + 1}.`);
  }

  const referenceAnchors = new Set([...reference.matchAll(/<a (?:id|name)="([^"]+)"/g)].map(([, id]) => id));
  for (const [, path, fragment] of v2.matchAll(/\]\((REFERENCE\.md|AGENT-HOOKS-DRAFT\.md|\.\.\/[^\s)#]+|schema\/examples\/[^\s)#]+|)(?:#([\w-]+))?\)/g)) {
    if (!path && fragment && !sections.has(fragment)) errors.push(`Broken V2 section link: #${fragment}.`);
    if (path === 'REFERENCE.md' && fragment && !referenceAnchors.has(fragment)) errors.push(`Missing generated reference anchor: #${fragment}.`);
    if (path && !exists(path)) errors.push(`Missing linked file: ${path}.`);
  }
  return { errors: [...new Set(errors)], mappings: ids.size };
}

export function readDraftV2() {
  const read = path => readFileSync(new URL(path, draft), 'utf8');
  return {
    original: read('AGENT-HOOKS-DRAFT.md'),
    v2: read('Agent-Hooks-Draft-V2.md'),
    ledger: read('Normative-Traceability.md'),
    reference: read('REFERENCE.md'),
    exists: path => existsSync(new URL(path, draft)),
  };
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const { errors, mappings } = checkDraftV2(readDraftV2());
  if (errors.length) {
    console.error(errors.join('\n'));
    process.exitCode = 1;
  } else {
    console.log(`Draft V2: ${mappings} original spans mapped; wording, RFC keywords, and links verified.`);
  }
}
