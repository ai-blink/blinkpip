// node extension/test/shortcuts.test.js — hppShortcutAction 시험(브라우저 불필요).
'use strict';
const assert = require('node:assert/strict');
const { test } = require('node:test');
const { hppShortcutAction } = require('../shortcuts.js');

const ev = (code, o = {}) => ({ altKey: true, shiftKey: true, ctrlKey: false, metaKey: false, code, ...o });

test('Alt+Shift+P/O/N/A는 각각 pip/frameless/native/app', () => {
  assert.equal(hppShortcutAction(ev('KeyP')), 'pip');
  assert.equal(hppShortcutAction(ev('KeyO')), 'frameless');
  assert.equal(hppShortcutAction(ev('KeyN')), 'native');
  assert.equal(hppShortcutAction(ev('KeyA')), 'app');
});

test('수식키가 하나만 눌리면 null', () => {
  assert.equal(hppShortcutAction(ev('KeyA', { shiftKey: false })), null);
  assert.equal(hppShortcutAction(ev('KeyA', { altKey: false })), null);
  assert.equal(hppShortcutAction(ev('KeyA', { altKey: false, shiftKey: false })), null);
});

test('Ctrl·Meta가 섞이면 null', () => {
  assert.equal(hppShortcutAction(ev('KeyA', { ctrlKey: true })), null);
  assert.equal(hppShortcutAction(ev('KeyP', { metaKey: true })), null);
});

test('다른 키는 null', () => {
  assert.equal(hppShortcutAction(ev('KeyB')), null);
  assert.equal(hppShortcutAction(ev('Digit1')), null);
});

test('객체 상속 속성 이름(toString 등)은 null', () => {
  for (const code of ['toString', 'constructor', '__proto__', 'hasOwnProperty']) {
    assert.equal(hppShortcutAction(ev(code)), null);
  }
});

test('글자(key)가 아니라 code 기준', () => {
  assert.equal(hppShortcutAction(ev('KeyA', { key: 'ㅁ' })), 'app');
  assert.equal(hppShortcutAction(ev('KeyB', { key: 'A' })), null);
  assert.equal(hppShortcutAction(ev('KeyP', { key: 'P' })), 'pip');
});

test('이벤트가 없거나 빈 객체면 던지지 않고 null', () => {
  for (const e of [null, undefined, {}]) {
    assert.doesNotThrow(() => hppShortcutAction(e));
    assert.equal(hppShortcutAction(e), null);
  }
});

test('code가 없거나 비정상이거나 대소문자가 다르면 null', () => {
  const { code: _omit, ...noCode } = ev('KeyP');
  assert.equal(hppShortcutAction(noCode), null);
  for (const code of ['', null, 'keyp', 'KEYP']) {
    assert.equal(hppShortcutAction(ev(code)), null);
  }
});

test('repeat·isComposing은 판정에 영향이 없다(현재 동작 고정)', () => {
  assert.equal(hppShortcutAction(ev('KeyP', { repeat: true })), 'pip');
  assert.equal(hppShortcutAction(ev('KeyP', { isComposing: true })), 'pip');
});
