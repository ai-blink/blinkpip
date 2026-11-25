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

// makeSettingsSaver: 가짜 타이머와 가짜 chrome.storage로 모아 쓰기를 확인한다.
function newSaver(initial = {}, delay) {
  const sets = [];
  const timers = new Map();
  let nextId = 1;
  const ctx = {
    // vm 안 객체는 prototype이 달라 값만 복사해 비교한다
    chrome: { storage: { local: { set: v => sets.push(JSON.parse(JSON.stringify(v))) } } },
    setTimeout: fn => { timers.set(nextId, fn); return nextId++; },
    clearTimeout: id => { timers.delete(id); },
  };
  vm.runInNewContext(fs.readFileSync(path.join(__dirname, '..', 'settings-fields.js'), 'utf8')
    + '\nthis.makeSettingsSaver = makeSettingsSaver;', ctx);
  const settings = { ...initial };
  const saver = ctx.makeSettingsSaver(settings, delay);
  const fire = () => { for (const [id, fn] of [...timers]) { timers.delete(id); fn(); } };
  return { saver, settings, sets, timers, fire };
}

test('saver: repeated changes to one key save only the last value', () => {
  const t = newSaver();
  t.saver.change('fontSize', 20); t.saver.change('fontSize', 30); t.saver.change('fontSize', 40);
  assert.equal(t.sets.length, 0);
  assert.equal(t.timers.size, 1); // 앞의 타이머는 취소되고 하나만 남는다
  t.fire();
  assert.deepEqual(t.sets, [{ fontSize: 40 }]);
  assert.equal(t.settings.fontSize, 40);
});
test('saver: different keys are saved together in one write', () => {
  const t = newSaver();
  t.saver.change('fontSize', 30); t.saver.change('outline', false); t.saver.change('lines', 3);
  t.fire();
  assert.deepEqual(t.sets, [{ fontSize: 30, outline: false, lines: 3 }]);
});
test('saver: only changed keys are written', () => {
  const t = newSaver({ fontSize: 28, outline: true, lines: 2 });
  t.saver.change('lines', 4);
  t.fire();
  assert.deepEqual(t.sets, [{ lines: 4 }]);
  t.saver.change('outline', false);
  t.fire();
  assert.deepEqual(t.sets[1], { outline: false });
});
test('saver: pending list is empty after flush (no repeat write)', () => {
  const t = newSaver();
  t.saver.change('fontSize', 30);
  t.fire();
  t.saver.flush();
  assert.equal(t.sets.length, 1);
  t.saver.change('lines', 3);
  t.fire();
  assert.deepEqual(t.sets, [{ fontSize: 30 }, { lines: 3 }]);
});
test('saver: flush while pending writes now and cancels the timer', () => {
  const t = newSaver();
  t.saver.change('fontSize', 30); t.saver.change('subPos', 'overlay');
  t.saver.flush();
  assert.deepEqual(t.sets, [{ fontSize: 30, subPos: 'overlay' }]);
  assert.equal(t.timers.size, 0);
  t.fire();
  assert.equal(t.sets.length, 1);
});
test('saver: flush with nothing pending writes nothing', () => {
  const t = newSaver();
  t.saver.flush();
  assert.equal(t.sets.length, 0);
});
console.log(`PASS ${passed} settings-fields checks`);
