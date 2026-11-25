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
test('탭에 id가 없으면 보내지 않고 안내 문장', async () => {
  const p = run(async () => ({ ok: true }), async () => [{}]);
  await p.click();
  assert.equal(p.calls.sent.length, 0);
  assert.equal(p.calls.closed, 0);
  assert.match(p.status(), /이 페이지에서는 보낼 수 없습니다/);
});
test('사유별 문구는 서로 다르고 비어 있지 않다', async () => {
  const texts = [];
  for (const reason of ['no-video', 'already-open']) {
    const p = run(async () => ({ ok: false, reason }));
    await p.click();
    assert.notEqual(p.status(), '');
    texts.push(p.status());
  }
  assert.notEqual(texts[0], texts[1]);
  assert.match(texts[0], /영상 위의 앱으로 버튼/);
});
test('모르는 사유·사유 없음이면 일반 안내 문장', async () => {
  for (const res of [{ ok: false }, { ok: false, reason: 'weird' }]) {
    const p = run(async () => res);
    await p.click();
    assert.equal(p.calls.closed, 0);
    assert.match(p.status(), /이 페이지에서는 보낼 수 없습니다/);
  }
});
test('실패 뒤 다시 눌러 성공하면 이전 안내를 지우고 닫는다', async () => {
  let n = 0;
  const p = run(async () => (n++ ? { ok: true } : { ok: false, reason: 'already-open' }));
  await p.click();
  assert.notEqual(p.status(), '');
  await p.click();
  assert.equal(p.status(), '');
  assert.equal(p.calls.closed, 1);
});
