'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const h = require('../handoff.js');

// Minimal DOM/event double exercises public dialog behavior; no browser or external URL opens.
class Element {
  constructor(doc, tag) { this.doc = doc; this.tagName = tag.toUpperCase(); this.children = []; this.parentNode = null; this.events = new Map(); this.attrs = new Map(); this.style = {}; this.dataset = {}; this.isConnected = false; this.checked = false; this.disabled = false; this.textContent = ''; doc.nodes.push(this); }
  append(...items) { for (const item of items) { item.parentNode = this; item.connect?.(this.isConnected); this.children.push(item); } }
  connect(value) { this.isConnected = value; for (const child of this.children) child.connect?.(value); this.shadow?.connect(value); }
  remove() { if (this.parentNode) this.parentNode.children = this.parentNode.children.filter(x => x !== this); this.connect(false); }
  setAttribute(name, value) { this.attrs.set(name, String(value)); }
  getAttribute(name) { return this.attrs.get(name) ?? null; }
  removeAttribute(name) { this.attrs.delete(name); }
  set href(value) { this.setAttribute('href', value); }
  get href() { return this.getAttribute('href') || ''; }
  attachShadow() { this.shadow = new Element(this.doc, 'shadow-root'); this.shadow.parentNode = this; this.shadow.host = this; return this.shadow; }
  addEventListener(type, fn) { if (!this.events.has(type)) this.events.set(type, []); this.events.get(type).push(fn); }
  removeEventListener(type, fn) { this.events.set(type, (this.events.get(type) || []).filter(listener => listener !== fn)); }
  focus() { this.doc.activeElement = this; for (let p = this.parentNode; p; p = p.parentNode) if (p.host) { p.activeElement = this; this.doc.activeElement = p.host; } }
  querySelectorAll() { const out = []; const walk = node => { for (const c of node.children) { if ((c.tagName === 'INPUT' && !c.disabled) || (c.tagName === 'A' && c.href) || c.tagName === 'BUTTON') out.push(c); walk(c); } }; walk(this); return out; }
  fire(type, extra = {}) {
    const event = { target: this, isTrusted: true, defaultPrevented: false, stopped: false, preventDefault() { this.defaultPrevented = true; }, stopPropagation() { this.stopped = true; }, ...extra };
    for (let p = this; p; p = p.parentNode) { if (p.shadow) event.target = p; for (const fn of p.events.get(type) || []) fn(event); if (event.stopped) break; }
    return event;
  }
  set innerHTML(_) { throw new Error('page-controlled HTML must not be used'); }
}
function fixture(pageUrl = 'https://example.test/watch', currentSrc = 'https://example.test/video.mp4', defaults, mutate) {
  const doc = { nodes: [], createElement(tag) { return new Element(this, tag); }, createTextNode(text) { const n = new Element(this, 'text'); n.textContent = text; return n; }, activeElement: null };
  doc.documentElement = new Element(doc, 'html'); doc.documentElement.connect(true);
  doc.defaultView = new Element(doc, 'window'); doc.defaultView.closed = false;
  const track = { mode: 'showing', kind: 'subtitles' };
  const video = { isConnected: true, currentSrc, currentTime: 12, playbackRate: 1.25, textTracks: [track], querySelectorAll: () => [{ track, src: 'https://example.test/ko.vtt' }], pause() { throw new Error('source must not be paused'); } };
  const context = { HPP_HANDOFF: h, document: doc };
  vm.runInNewContext(fs.readFileSync(path.join(__dirname, '..', 'handoff-ui.js'), 'utf8') + '\nthis.api = HPP_HANDOFF_UI;', context);
  mutate?.(video);
  context.api.open(video, pageUrl, doc, defaults);
  const get = predicate => doc.nodes.find(n => n.isConnected && predicate(n));
  return { doc, video, api: context.api, get, option: key => get(n => n.dataset.option === key), launch: get(n => n.tagName === 'A'), panel: get(n => n.tagName === 'SECTION') };
}
let passed = 0;
function test(name, run) { run(); passed++; console.log('PASS ' + name); }
test('mock defaults send time only', () => {
  const f = fixture(); assert.equal(f.option('time').checked, true);
  for (const option of ['subtitle', 'speed', 'pip']) assert.equal(f.option(option).checked, false);
  assert.deepEqual([...new URL(f.launch.href).searchParams.keys()], ['v', 'url', 't']);
});
test('inner shadow click preserves dialog', () => { const f = fixture(); f.option('time').fire('click'); assert.equal(f.api.isOpen, true); });
test('untrusted final click cannot navigate', () => { const f = fixture(); assert.equal(f.launch.fire('click', { isTrusted: false }).defaultPrevented, true); });
test('trusted final click resamples time and leaves source playing', () => { const f = fixture(); f.video.currentTime = 44.5; assert.equal(f.launch.fire('click').defaultPrevented, false); assert.equal(new URL(f.launch.href).searchParams.get('t'), '44.5'); });
test('source replacement requires second reviewed click', () => { const f = fixture(); f.video.currentSrc = 'https://example.test/replaced.mp4'; assert.equal(f.launch.fire('click').defaultPrevented, true); assert.equal(f.launch.fire('click').defaultPrevented, false); });
test('SPA page changes with same blob require refreshed preview', () => {
  let page = 'https://example.test/watch/old';
  const f = fixture(() => page, 'blob:https://example.test/unchanged');
  assert.equal(new URL(f.launch.href).searchParams.get('url'), page);
  page = 'https://example.test/watch/new'; f.video.currentTime = 23;
  assert.equal(f.launch.fire('click').defaultPrevented, true);
  assert.equal(new URL(f.launch.href).searchParams.get('url'), page);
  assert.equal(f.launch.fire('click').defaultPrevented, false);
  const query = new URL(f.launch.href).searchParams;
  assert.equal(query.get('url'), page); assert.equal(query.get('t'), '23');
});
test('middle click blocks stale SPA link navigation', () => {
  let page = 'https://example.test/watch/old';
  const f = fixture(() => page, 'blob:https://example.test/unchanged');
  page = 'https://example.test/watch/new'; f.video.currentTime = 75;
  const event = f.launch.fire('auxclick', { button: 1 });
  assert.equal(event.defaultPrevented, true); assert.equal(event.stopped, true);
  assert.equal(f.launch.fire('click').defaultPrevented, true);
  assert.equal(f.launch.fire('click').defaultPrevented, false);
  assert.equal(new URL(f.launch.href).searchParams.get('url'), page);
});
test('checked metadata reaches encoded request', () => { const f = fixture(); for (const key of ['subtitle', 'speed', 'pip']) { f.option(key).checked = true; f.option(key).fire('change'); } const q = new URL(f.launch.href).searchParams; assert.equal(q.get('sub'), 'https://example.test/ko.vtt'); assert.equal(q.get('speed'), '1.25'); assert.equal(q.get('pip'), '1'); });
test('disconnected video cannot launch', () => { const f = fixture(); f.video.isConnected = false; assert.equal(f.launch.fire('click').defaultPrevented, true); assert.equal(f.launch.href, ''); });
test('Space stays in dialog without preventing checkbox default', () => {
  const f = fixture(); let siteKeys = 0;
  f.doc.documentElement.addEventListener('keydown', () => siteKeys++);
  const event = f.option('time').fire('keydown', { key: ' ' });
  assert.equal(siteKeys, 0); assert.equal(event.stopped, true); assert.equal(event.defaultPrevented, false);
});
test('Space release stays in dialog without preventing checkbox default', () => {
  const f = fixture(); let siteReleases = 0;
  f.doc.documentElement.addEventListener('keyup', () => siteReleases++);
  const event = f.option('time').fire('keyup', { key: ' ' });
  assert.equal(siteReleases, 0); assert.equal(event.stopped, true); assert.equal(event.defaultPrevented, false);
});
test('PiP document pagehide removes dialog and clears shared active state', () => {
  const f = fixture(); f.doc.defaultView.closed = true;
  f.doc.defaultView.fire('pagehide');
  assert.equal(f.api.isOpen, false); assert.equal(f.panel.isConnected, false);
  assert.equal(f.doc.defaultView.events.get('pagehide').length, 0);
});
test('replacing a dialog removes its old pagehide listener', () => {
  const f = fixture(); const oldPanel = f.panel;
  f.api.open(f.video, 'https://example.test/watch', f.doc);
  assert.equal(oldPanel.isConnected, false); assert.equal(f.api.isOpen, true);
  assert.equal(f.doc.defaultView.events.get('pagehide').length, 1);
  f.doc.defaultView.fire('pagehide'); assert.equal(f.api.isOpen, false);
});
test('Escape closes owned dialog', () => { const f = fixture(); f.panel.fire('keydown', { key: 'Escape' }); assert.equal(f.api.isOpen, false); });
test('initial defaults object sets checkbox state and link query', () => {
  const f = fixture(undefined, undefined, { time: false, subtitle: true, speed: true, pip: true });
  assert.equal(f.option('time').checked, false);
  for (const k of ['subtitle', 'speed', 'pip']) assert.equal(f.option(k).checked, true);
  const q = new URL(f.launch.href).searchParams;
  assert.equal(q.has('t'), false); assert.equal(q.get('speed'), '1.25'); assert.equal(q.get('pip'), '1'); assert.ok(q.has('sub'));
});
test('non-boolean defaults fall back to fixed values', () => {
  const f = fixture(undefined, undefined, { time: 'no', subtitle: 1, speed: null });
  assert.equal(f.option('time').checked, true);
  for (const k of ['subtitle', 'speed', 'pip']) assert.equal(f.option(k).checked, false);
});
test('defaults on but unusable options stay off and disabled', () => {
  const f = fixture(undefined, undefined, { time: true, subtitle: true, speed: false, pip: false }, v => { v.currentTime = NaN; v.querySelectorAll = () => []; });
  for (const k of ['time', 'subtitle']) { assert.equal(f.option(k).checked, false); assert.equal(f.option(k).disabled, true); }
});
test('Cancel button closes dialog', () => {
  const f = fixture(); const cancel = f.get(n => n.tagName === 'BUTTON');
  cancel.fire('click');
  assert.equal(f.api.isOpen, false); assert.equal(f.panel.isConnected, false);
});
test('click on backdrop closes, click inside panel does not', () => {
  const f = fixture(); f.panel.fire('click'); assert.equal(f.api.isOpen, true);
  const host = f.panel.parentNode.host; // shadow root -> host element
  host.fire('click', { target: host }); assert.equal(f.api.isOpen, false);
});
// 코드의 실제 동작: 다시 열면 거부가 아니라 기존 창을 닫고 새로 열어 하나만 남긴다.
test('opening again replaces the dialog so exactly one stays open', () => {
  const f = fixture(); const old = f.panel;
  f.api.open(f.video, 'https://example.test/watch', f.doc);
  assert.equal(old.isConnected, false); assert.equal(f.api.isOpen, true);
  assert.equal(f.doc.nodes.filter(n => n.isConnected && n.tagName === 'SECTION').length, 1);
});
test('URL change shows notice on first click, navigates only on second', () => {
  let page = 'https://example.test/watch/a';
  const f = fixture(() => page, 'blob:https://example.test/same');
  const status = f.get(n => n.id === 'status');
  page = 'https://example.test/watch/b';
  assert.equal(f.launch.fire('click').defaultPrevented, true);
  assert.match(status.textContent, /바뀌었습니다/);
  assert.equal(f.api.isOpen, true);
  assert.equal(new URL(f.launch.href).searchParams.get('url'), page);
  assert.equal(f.launch.fire('click').defaultPrevented, false);
  assert.doesNotMatch(status.textContent, /바뀌었습니다/);
});
test('untrusted click after URL change neither navigates nor confirms the new preview', () => {
  let page = 'https://example.test/watch/a';
  const f = fixture(() => page, 'blob:https://example.test/same');
  page = 'https://example.test/watch/b';
  assert.equal(f.launch.fire('click', { isTrusted: false }).defaultPrevented, true);
  assert.equal(f.launch.fire('click').defaultPrevented, true); // 신뢰된 확인 클릭이 여전히 필요
  assert.equal(f.launch.fire('click').defaultPrevented, false);
});
test('video removed before click: notice shown, no link, no navigation', () => {
  const f = fixture(); const status = f.get(n => n.id === 'status');
  f.video.isConnected = false;
  assert.notEqual(status.textContent, '선택한 영상이 페이지에서 사라졌습니다.'); // 클릭 전에는 오류 안내가 없다
  assert.equal(f.launch.fire('click').defaultPrevented, true);
  assert.equal(f.launch.href, ''); assert.equal(f.launch.getAttribute('aria-disabled'), 'true');
  assert.equal(status.textContent, '선택한 영상이 페이지에서 사라졌습니다.'); // 클릭 시점 갱신
  assert.equal(f.api.isOpen, true);
});
// content.js는 범위 밖이라 읽기만 한다. 실제 onMessage 리스너 소스를 잘라 vm에서 실행하고
// chrome·pickVideo·handoffDefaults만 대역으로 둔다(한계: 나머지 content.js 전역은 실행하지 않는다).
test('popup message while open answers already-open and keeps dialog and choices', () => {
  const f = fixture();
  const src = fs.readFileSync(path.join(__dirname, '..', 'content.js'), 'utf8');
  const start = src.lastIndexOf('chrome.runtime.onMessage.addListener('); // 팝업 요청 리스너는 파일 끝쪽 마지막 것
  assert.ok(start >= 0);
  const end = src.indexOf('\n});', start) + 4;
  let listener; let opens = 0;
  const ui = { get isOpen() { return f.api.isOpen; }, open(...a) { opens++; return f.api.open(...a); } };
  const ctx = {
    chrome: { runtime: { id: 'ext', onMessage: { addListener: fn => { listener = fn; } } } },
    IN_IFRAME: false, HPP_HANDOFF_UI: ui, hppHandoffRequest: require('../handoff-request.js').hppHandoffRequest,
    pickVideo: () => f.video, handoffDefaults: () => undefined, location: { href: 'https://example.test/watch' }, document: f.doc,
  };
  vm.runInNewContext(src.slice(start, end), ctx);
  assert.equal(typeof listener, 'function');
  f.option('speed').checked = true; f.option('speed').fire('change'); f.option('time').checked = false; f.option('time').fire('change');
  const panel = f.panel; let reply;
  listener({ type: 'hppOpenHandoff' }, { id: 'ext' }, r => { reply = r; });
  assert.equal(JSON.stringify(reply), JSON.stringify({ ok: false, reason: 'already-open' })); // vm 객체라 프로토타입이 달라 문자열로 비교
  assert.equal(opens, 0);
  assert.equal(f.get(n => n.tagName === 'SECTION'), panel); // 메시지 처리 후 연결된 패널을 다시 조회
  assert.equal(panel.isConnected, true); assert.equal(f.api.isOpen, true);
  assert.equal(f.option('speed').checked, true); assert.equal(f.option('time').checked, false);
  // 대조군: 닫은 뒤에는 같은 메시지가 실제로 열기를 호출한다
  panel.fire('keydown', { key: 'Escape' });
  listener({ type: 'hppOpenHandoff' }, { id: 'ext' }, r => { reply = r; });
  assert.equal(JSON.stringify(reply), JSON.stringify({ ok: true })); assert.equal(opens, 1);
});
console.log(`PASS ${passed} handoff dialog behavior checks (DOM double, not browser verification)`);
