'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');

// 가짜 chrome으로 background.js의 메시지 처리만 검사한다. 실제 서비스 워커 동작은 별도 확인 대상이다.
function setup() {
  const calls = { tabsUpdate: [], winUpdate: [], winCreate: [], winRemove: [] };
  const store = {};
  let listener, removedListener, nextWin = 100;
  const chrome = {
    runtime: { id: 'me', onMessage: { addListener: f => { listener = f; } } },
    tabs: {
      onRemoved: { addListener: f => { removedListener = f; } },
      update: async (id, p) => { calls.tabsUpdate.push([id, p]); return { windowId: 9 }; },
    },
    windows: {
      update: async (id, p) => { calls.winUpdate.push([id, p]); },
      create: async o => { calls.winCreate.push(o); return { id: nextWin++ }; },
      remove: async id => { calls.winRemove.push(id); },
    },
    storage: { session: {
      get: async () => JSON.parse(JSON.stringify(store)),
      set: async o => { Object.assign(store, JSON.parse(JSON.stringify(o))); },
    } },
  };
  vm.runInNewContext(fs.readFileSync(path.join(__dirname, '..', 'background.js'), 'utf8'), { chrome });
  const tick = () => new Promise(r => setTimeout(r, 10));
  return { calls, store, send: (msg, sender) => listener(msg, sender), removed: id => removedListener(id), tick };
}
const plain = v => JSON.parse(JSON.stringify(v));

test('다른 확장 id의 메시지는 무시한다', async () => {
  const b = setup();
  b.send({ type: 'focusTab' }, { id: 'other', tab: { id: 5 } });
  b.send({ type: 'openControls' }, { id: 'other', tab: { id: 5 }, frameId: 0 });
  await b.tick();
  assert.equal(b.calls.tabsUpdate.length, 0);
  assert.equal(b.calls.winCreate.length, 0);
});

test('focusTab은 탭을 활성화하고 그 창에 포커스를 준다', async () => {
  const b = setup();
  b.send({ type: 'focusTab' }, { id: 'me', tab: { id: 5 } });
  await b.tick();
  assert.deepEqual(plain(b.calls.tabsUpdate), [[5, { active: true }]]);
  assert.deepEqual(plain(b.calls.winUpdate), [[9, { focused: true }]]);
});

test('openControls는 컨트롤 창 URL에 tab·frame을 넣고 창 id를 저장한다', async () => {
  const b = setup();
  b.send({ type: 'openControls' }, { id: 'me', tab: { id: 5 }, frameId: 3 });
  await b.tick();
  assert.equal(b.calls.winCreate.length, 1);
  assert.equal(b.calls.winCreate[0].url, 'controls.html?tab=5&frame=3');
  assert.equal(b.calls.winCreate[0].type, 'popup');
  assert.deepEqual(plain(b.store.ctrlWins), { 5: 100 });
});

test('탭 없는 곳(컨트롤 창)에서 온 openControls는 무시한다', async () => {
  const b = setup();
  b.send({ type: 'openControls', tabId: 5 }, { id: 'me' });
  await b.tick();
  assert.equal(b.calls.winCreate.length, 0);
});

test('controlsBye는 msg.tabId의 저장된 창을 닫고 기록을 지운다', async () => {
  const b = setup();
  b.send({ type: 'openControls' }, { id: 'me', tab: { id: 5 }, frameId: 0 });
  await b.tick();
  b.send({ type: 'controlsBye', tabId: 5 }, { id: 'me' });
  await b.tick();
  assert.deepEqual(plain(b.calls.winRemove), [100]);
  assert.deepEqual(plain(b.store.ctrlWins), {});
});

test('탭이 닫히면 저장된 창을 닫고 기록을 지운다, 기록이 없으면 아무 일도 없다', async () => {
  const b = setup();
  b.send({ type: 'openControls' }, { id: 'me', tab: { id: 5 }, frameId: 0 });
  await b.tick();
  await b.removed(6);
  assert.deepEqual(plain(b.calls.winRemove), []);
  await b.removed(5);
  assert.deepEqual(plain(b.calls.winRemove), [100]);
  assert.deepEqual(plain(b.store.ctrlWins), {});
});

test('openControls를 다시 보내면 이전 창을 닫고 새 창으로 바꾼다', async () => {
  const b = setup();
  b.send({ type: 'openControls' }, { id: 'me', tab: { id: 5 }, frameId: 0 });
  await b.tick();
  b.send({ type: 'openControls' }, { id: 'me', tab: { id: 5 }, frameId: 0 });
  await b.tick();
  assert.deepEqual(plain(b.calls.winRemove), [100]);
  assert.deepEqual(plain(b.store.ctrlWins), { 5: 101 });
});
