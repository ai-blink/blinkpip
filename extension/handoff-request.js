'use strict';
// 팝업의 «앱으로 보내기» 요청을 content script가 받아도 되는지 판정하는 순수 함수.
// ctx = { extensionId, inIframe, video, isOpen }
function hppHandoffRequest(msg, sender, ctx) {
  if (!msg || msg.type !== 'hppOpenHandoff') return null;
  if (!sender || !ctx || sender.id !== ctx.extensionId) return null;
  if (ctx.inIframe) return null;
  if (ctx.isOpen) return { ok: false, reason: 'already-open' };
  if (!ctx.video) return { ok: false, reason: 'no-video' };
  return { ok: true, open: true };
}
if (typeof module !== 'undefined' && module.exports) module.exports = { hppHandoffRequest };
