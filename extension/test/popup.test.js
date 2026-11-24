'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');

// 가짜 chrome·DOM으로 popup.js의 보내기 버튼 흐름만 검사한다.
function run(sendMessage, query = async () => [{ id: 7 }], onRuntime) {
  const els = {};
  const el = id => (els[id] ||= { id, textContent: '', handlers: {}, addEventListener(t, f) { this.handlers[t] = f; }, append() {} });
  const calls = { sent: [], closed: 0 };
  const chrome = {
    runtime: {},
    storage: { local: { get() {} } },
    tabs: { query, sendMessage: async (...a) => { calls.sent.push(a); return sendMessage(...a); } },
  };
  onRuntime?.(chrome.runtime);
  const context = {
    chrome, HPP_FORM_CSS: '', HPP_DEFAULTS: {}, HPP_HANDOFF_FIELDS: [], makeSettingsSaver: () => ({}), buildSettingsForm: () => ({ el: {} }),
    document: { getElementById: el }, window: { close: () => calls.closed++, addEventListener() {} },
  };
  vm.runInNewContext(fs.readFileSync(path.join(__dirname, '..', 'popup.js'), 'utf8'), context);
  return { click: () => els.send.handlers.click(), status: () => els['send-status'].textContent, calls };
}

test('정상 응답이면 팝업을 닫고 frameId 0으로 보낸다', async () => {
  const p = run(async () => ({ ok: true }));
  await p.click();
  assert.equal(p.calls.closed, 1);
  assert.equal(JSON.stringify(p.calls.sent[0]), JSON.stringify([7, { type: 'hppOpenHandoff' }, { frameId: 0 }]));
});
test('ok:false면 이유 문장을 보인다', async () => {
  const p = run(async () => ({ ok: false, reason: 'no-video' }));
  await p.click();
  assert.equal(p.calls.closed, 0);
  assert.match(p.status(), /영상을 찾지 못했습니다/);
  const q = run(async () => ({ ok: false, reason: 'already-open' }));
  await q.click();
  assert.equal(q.status(), '이미 보내기 창이 열려 있습니다.');
});
test('오류·응답 없음이면 안내 문장', async () => {
  for (const f of [async () => { throw new Error('Receiving end does not exist'); }, async () => undefined]) {
    const p = run(f);
    await p.click();
    assert.equal(p.calls.closed, 0);
    assert.match(p.status(), /이 페이지에서는 보낼 수 없습니다/);
  }
});
test('runtime.lastError가 설정되면 닫지 않고 안내 문장', async () => {
  let rt;
  const p = run(async () => { rt.lastError = { message: 'Could not establish connection' }; return { ok: true }; }, undefined, r => { rt = r; });
  await p.click();
  assert.equal(p.calls.closed, 0);
  assert.match(p.status(), /이 페이지에서는 보낼 수 없습니다/);
});
test('활성 탭이 없으면 안내 문장', async () => {
  const p = run(async () => ({ ok: true }), async () => []);
  await p.click();
  assert.match(p.status(), /이 페이지에서는 보낼 수 없습니다/);
});
