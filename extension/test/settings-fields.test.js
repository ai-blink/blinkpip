'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

// settings-fields.js is a plain script (no exports); load it in a vm context with a tiny DOM double.
class El {
  constructor(tag) { this.tag = tag; this.children = []; this.attrs = {}; }
  append(...c) { this.children.push(...c); }
  setAttribute(k, v) { this.attrs[k] = v; }
}
const doc = { createElement: tag => new El(tag), defaultView: {} };
const context = { document: doc };
vm.runInNewContext(fs.readFileSync(path.join(__dirname, '..', 'settings-fields.js'), 'utf8')
  + '\nthis.api = { HPP_DEFAULTS, HPP_FIELDS, HPP_HANDOFF_FIELDS, buildSettingsForm };', context);
const { HPP_DEFAULTS, HPP_FIELDS, HPP_HANDOFF_FIELDS, buildSettingsForm } = context.api;
const names = form => [...form.el.children].filter(c => c.className === 'hpp-name').map(c => c.textContent);

let passed = 0;
function test(name, run) { run(); passed++; console.log('PASS ' + name); }

const handoffKeys = ['handoffTime', 'handoffSubtitle', 'handoffSpeed', 'handoffPip'];
test('HPP_FIELDS has no handoff keys', () => {
  for (const k of handoffKeys) assert.equal(HPP_FIELDS.some(f => f.key === k), false);
});
test('HPP_HANDOFF_FIELDS keys exist in HPP_DEFAULTS', () => {
  assert.deepEqual([...HPP_HANDOFF_FIELDS.map(f => f.key)], handoffKeys);
  for (const f of HPP_HANDOFF_FIELDS) { assert.equal(f.type, 'check'); assert.equal(typeof HPP_DEFAULTS[f.key], 'boolean'); }
  assert.deepEqual(handoffKeys.map(k => HPP_DEFAULTS[k]), [true, false, false, false]);
});
test('buildSettingsForm without fields draws HPP_FIELDS only', () => {
  const form = buildSettingsForm(doc, { ...HPP_DEFAULTS }, () => {}, () => {});
  assert.deepEqual(names(form), [...HPP_FIELDS.map(f => f.label)]);
});
test('buildSettingsForm with fields draws the given list', () => {
  const form = buildSettingsForm(doc, { ...HPP_DEFAULTS }, () => {}, () => {}, HPP_HANDOFF_FIELDS);
  assert.deepEqual(names(form), [...HPP_HANDOFF_FIELDS.map(f => f.label)]);
});
console.log(`PASS ${passed} settings-fields checks`);
