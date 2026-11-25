'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const { fmt } = require('../bar-ui.js');

test('fmt: 분·시 경계', () => {
  assert.equal(fmt(0), '0:00');
  assert.equal(fmt(59), '0:59');
  assert.equal(fmt(60), '1:00');
  assert.equal(fmt(3599), '59:59');
  assert.equal(fmt(3600), '1:00:00');
});

test('fmt: 소수점은 내림', () => {
  assert.equal(fmt(59.9), '0:59');
  assert.equal(fmt(3599.99), '59:59');
});

test('fmt: NaN·Infinity·음수는 0:00', () => {
  assert.equal(fmt(NaN), '0:00');
  assert.equal(fmt(Infinity), '0:00');
  assert.equal(fmt(-Infinity), '0:00');
  assert.equal(fmt(-5), '0:00');
  assert.equal(fmt(-0.5), '0:00');
});

// ---- 키보드 조작: DOM 대역 + 가짜 player ----
const { buildBar } = require('../bar-ui.js');

function makeEl(tag) {
  const e = {
    tagName: tag.toUpperCase(), children: [], attrs: {}, style: {}, dataset: {}, textContent: '', value: '', disabled: false,
    _cls: new Set(), events: {},
    setAttribute(k, v) { this.attrs[k] = String(v); if (k.startsWith('data-')) this.dataset[k.slice(5)] = String(v); },
    append(...k) { this.children.push(...k); },
    addEventListener(t, fn) { (this.events[t] ||= []).push(fn); },
    click() { this.onclick?.({ target: this }); },
    getBoundingClientRect() { return { left: 0, top: 0, bottom: 0 }; },
  };
  e.classList = {
    add: c => e._cls.add(c), remove: c => e._cls.delete(c),
    contains: c => e._cls.has(c), toggle: (c, on) => { if (on) e._cls.add(c); else e._cls.delete(c); },
  };
  return e;
}

function barFixture(rate = 1, seconds = 10) {
  const doc = { events: {}, createElement: makeEl, addEventListener(t, fn) { (this.events[t] ||= []).push(fn); } };
  doc.defaultView = { innerWidth: 800, innerHeight: 600, addEventListener() {} };
  const calls = [];
  const st = { paused: true, currentTime: 0, duration: 100, muted: false, volume: 1, rate };
  const player = {
    state: () => st,
    toggle: () => calls.push(['toggle']),
    seekBy: s => calls.push(['seekBy', s]),
    seekTo: () => {}, setVolume: () => {},
    toggleMute: () => calls.push(['toggleMute']),
    setRate: r => calls.push(['setRate', r]),
    onChange: () => () => {},
  };
  buildBar(doc, player, { seekSeconds: () => seconds, onOrig() {} });
  const key = (code, tag = 'DIV') => {
    const ev = { code, target: { tagName: tag }, defaultPrevented: false, preventDefault() { this.defaultPrevented = true; } };
    doc.events.keydown.forEach(fn => fn(ev));
    return ev;
  };
  return { calls, key };
}

test('키보드: Space는 toggle하고 기본 동작을 막는다', () => {
  const f = barFixture();
  const ev = f.key('Space');
  assert.deepEqual(f.calls, [['toggle']]);
  assert.equal(ev.defaultPrevented, true);
});

test('키보드: 좌우 방향키는 seekBy(∓seekSeconds)', () => {
  const f = barFixture();
  f.key('ArrowLeft'); f.key('ArrowRight');
  assert.deepEqual(f.calls, [['seekBy', -10], ['seekBy', 10]]);
});

test('키보드: 방향키는 10초가 아닌 seekSeconds 설정값을 쓴다', () => {
  const f = barFixture(1, 25);
  f.key('ArrowLeft'); f.key('ArrowRight');
  assert.deepEqual(f.calls, [['seekBy', -25], ['seekBy', 25]]);
});

test('키보드: M은 toggleMute', () => {
  const f = barFixture();
  f.key('KeyM');
  assert.deepEqual(f.calls, [['toggleMute']]);
});

test('키보드: 대괄호는 속도 0.25 단위', () => {
  const f = barFixture(1);
  f.key('BracketLeft'); f.key('BracketRight');
  assert.deepEqual(f.calls, [['setRate', 0.75], ['setRate', 1.25]]);
});

test('키보드: 속도는 최소 0.25·최대 4에서 멈춘다', () => {
  const lo = barFixture(0.25); lo.key('BracketLeft');
  assert.deepEqual(lo.calls, [['setRate', 0.25]]);
  const hi = barFixture(4); hi.key('BracketRight');
  assert.deepEqual(hi.calls, [['setRate', 4]]);
});

test('키보드: INPUT·SELECT에 포커스가 있으면 무시', () => {
  const f = barFixture();
  for (const tag of ['INPUT', 'SELECT']) {
    for (const c of ['Space', 'ArrowLeft', 'ArrowRight', 'KeyM', 'BracketLeft', 'BracketRight']) {
      assert.equal(f.key(c, tag).defaultPrevented, false, `${tag} ${c}`);
    }
  }
  assert.deepEqual(f.calls, []);
});
