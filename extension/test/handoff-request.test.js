'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const { hppHandoffRequest } = require('../handoff-request.js');

const msg = { type: 'hppOpenHandoff' };
const sender = { id: 'me' };
const ctx = (o = {}) => ({ extensionId: 'me', inIframe: false, video: {}, isOpen: false, ...o });

test('다른 확장에서 온 요청은 무시', () => {
  assert.equal(hppHandoffRequest(msg, { id: 'other' }, ctx()), null);
  assert.equal(hppHandoffRequest(msg, {}, ctx()), null);
});
test('다른 종류의 메시지는 무시', () => {
  assert.equal(hppHandoffRequest({ type: 'x' }, sender, ctx()), null);
  assert.equal(hppHandoffRequest(null, sender, ctx()), null);
});
test('iframe이면 무시', () => {
  assert.equal(hppHandoffRequest(msg, sender, ctx({ inIframe: true })), null);
});
test('이미 열려 있으면 already-open', () => {
  assert.deepEqual(hppHandoffRequest(msg, sender, ctx({ isOpen: true })), { ok: false, reason: 'already-open' });
});
test('영상이 없으면 no-video', () => {
  assert.deepEqual(hppHandoffRequest(msg, sender, ctx({ video: null })), { ok: false, reason: 'no-video' });
});
test('정상이면 open', () => {
  assert.deepEqual(hppHandoffRequest(msg, sender, ctx()), { ok: true, open: true });
});
