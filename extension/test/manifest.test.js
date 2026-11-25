'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const extDir = path.join(__dirname, '..');
const manifest = JSON.parse(fs.readFileSync(path.join(extDir, 'manifest.json'), 'utf8'));
const scripts = manifest.content_scripts.flatMap(cs => cs.js || []);

// 디렉터리도 existsSync는 true라서 일반 파일인지 본다.
function isFile(rel) {
  try { return fs.statSync(path.join(extDir, rel)).isFile(); } catch { return false; }
}

test('manifest_version은 3', () => {
  assert.equal(manifest.manifest_version, 3);
});

test('permissions는 정확히 storage 하나', () => {
  assert.deepEqual(manifest.permissions, ['storage']);
});

test('content_scripts의 모든 js 파일이 디스크의 일반 파일이다', () => {
  assert.ok(scripts.length > 0);
  for (const f of scripts) {
    assert.ok(isFile(f), `${f} 없음(또는 파일이 아님)`);
  }
});

test('content.js를 싣는 항목에서 settings-fields.js가 첫째, content.js가 마지막', () => {
  const entries = manifest.content_scripts.filter(cs => (cs.js || []).includes('content.js'));
  assert.equal(entries.length, 1, 'content.js는 한 항목에만 있어야 한다');
  const js = entries[0].js;
  assert.equal(js[0], 'settings-fields.js');
  assert.equal(js[js.length - 1], 'content.js');
});

test('service_worker 파일이 있다(일반 파일)', () => {
  const sw = manifest.background && manifest.background.service_worker;
  assert.ok(sw, 'service_worker 미지정');
  assert.ok(isFile(sw), `${sw} 없음(또는 파일이 아님)`);
});
