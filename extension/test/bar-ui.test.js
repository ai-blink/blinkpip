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
