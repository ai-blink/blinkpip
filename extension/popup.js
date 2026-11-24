'use strict';
document.getElementById('form-css').textContent = HPP_FORM_CSS;

const SEND_REASONS = {
  'no-video': '이 탭 맨 위 화면에서 영상을 찾지 못했습니다. 영상 위의 앱으로 버튼을 써 주세요.',
  'already-open': '이미 보내기 창이 열려 있습니다.',
};
const SEND_FAIL = '이 페이지에서는 보낼 수 없습니다. 페이지를 새로고침한 뒤 다시 시도해 주세요.';
const sendStatus = document.getElementById('send-status');
document.getElementById('send').addEventListener('click', async () => {
  sendStatus.textContent = '';
  try {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    if (!tab || tab.id == null) throw new Error('no tab');
    const res = await chrome.tabs.sendMessage(tab.id, { type: 'hppOpenHandoff' }, { frameId: 0 });
    if (chrome.runtime.lastError || !res) throw new Error('no response');
    if (res.ok) window.close();
    else sendStatus.textContent = SEND_REASONS[res.reason] || SEND_FAIL;
  } catch {
    void chrome.runtime.lastError;
    sendStatus.textContent = SEND_FAIL;
  }
});

chrome.storage.local.get(HPP_DEFAULTS, v => {
  const settings = { ...HPP_DEFAULTS, ...v };
  const saver = makeSettingsSaver(settings);
  const form = buildSettingsForm(document, settings, saver.change, saver.flush);
  document.getElementById('form').append(form.el);
  const handoff = buildSettingsForm(document, settings, saver.change, saver.flush, HPP_HANDOFF_FIELDS);
  document.getElementById('handoff-form').append(handoff.el);
  window.addEventListener('pagehide', saver.flush); // 팝업이 닫히기 전에 마지막 변경을 저장
});
