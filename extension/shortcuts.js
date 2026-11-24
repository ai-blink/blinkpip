// 키 이벤트 → 동작 판정(순수 함수). 브라우저에서는 전역 함수, node에서는 module.exports.
'use strict';
const HPP_SHORTCUT_CODES = { KeyP: 'pip', KeyO: 'frameless', KeyN: 'native', KeyA: 'app' };

// Alt+Shift가 눌리고 Ctrl·Meta가 안 눌렸을 때만 동작 이름을 돌려준다. 글자 대신 e.code 기준.
function hppShortcutAction(e) {
  if (!e || !e.altKey || !e.shiftKey || e.ctrlKey || e.metaKey) return null;
  return Object.hasOwn(HPP_SHORTCUT_CODES, e.code) ? HPP_SHORTCUT_CODES[e.code] : null;
}

if (typeof module !== 'undefined') module.exports = { hppShortcutAction };
