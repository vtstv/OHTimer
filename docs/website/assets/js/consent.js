/* OHTimer landing-page analytics, gated independently of site preferences. */
(() => {
  'use strict';
  const key = 'ohtimer-analytics-choice';
  const banner = document.getElementById('site-consent');
  const dialog = document.getElementById('site-consent-dialog');
  const optional = document.getElementById('site-consent-analytics');
  const accepted = 'accepted';
  const essential = 'essential';
  if (!banner || !dialog || !optional) return;

  const readChoice = () => {
    try {
      const value = localStorage.getItem(key);
      return value === accepted || value === essential ? value : null;
    } catch { return null; }
  };

  const privacySignal = () => {
    const dnt = navigator.doNotTrack || window.doNotTrack;
    return navigator.globalPrivacyControl === true || dnt === '1' || dnt === 'yes';
  };

  function clearLegacyIdentifiers() {
    try {
      for (const id of ['vyris_sid', 'vyris_stime', 'vyris_vid', 'vyris_uid', 'vyris_traits']) localStorage.removeItem(id);
      sessionStorage.removeItem('vyris_tab_replay');
    } catch {}
    try {
      const names = document.cookie.split(';').map(cookie => cookie.trim().split('=')[0]);
      for (const id of ['vyris_sid', 'vyris_stime', 'vyris_vid']) {
        if (names.includes(id)) document.cookie = id + '=; Path=/; Max-Age=0; SameSite=Lax' + (location.protocol === 'https:' ? '; Secure' : '');
      }
    } catch {}
  }

  let choice = readChoice();
  let pending = null;

  function syncAnalytics() {
    const permitted = choice === accepted && !privacySignal();
    if (!permitted) {
      window.Vyris?.optOut?.();
      return;
    }
    if (window.Vyris) {
      window.Vyris.setConsent?.('cookieless');
      return;
    }
    if (pending) return;

    const script = document.createElement('script');
    script.src = 'https://vyris.murr.li/vyris.js?v=c-1';
    script.async = true;
    script.dataset.site = 'vx_ohtimer';
    script.dataset.cookieFree = 'true';
    script.dataset.requireConsent = 'strict';
    // Consent is rechecked at load; disable automatic tracking and capture hooks.
    script.dataset.autoTrack = 'false';
    script.addEventListener('load', () => {
      pending = null;
      if (window.Vyris) syncAnalytics();
      else script.remove();
    }, { once: true });
    script.addEventListener('error', () => {
      pending = null;
      script.remove();
    }, { once: true });
    pending = script;
    document.head.append(script);
  }

  function render() {
    const blocked = privacySignal();
    banner.hidden = choice !== null;
    optional.disabled = blocked;
    optional.checked = choice === accepted && !blocked;
    document.querySelectorAll('[data-consent-blocked]').forEach(node => { node.hidden = !blocked; });
    banner.querySelector('[data-consent-choice="accepted"]').disabled = blocked;
  }

  function save(next) {
    choice = next === accepted && !privacySignal() ? accepted : essential;
    try {
      localStorage.setItem(key, choice);
      if (localStorage.getItem(key) !== choice) choice = essential;
    } catch { choice = essential; }
    render();
    syncAnalytics();
  }

  document.querySelectorAll('[data-consent-open]').forEach(button => {
    button.addEventListener('click', () => {
      render();
      if (!dialog.open) dialog.showModal();
    });
  });
  document.querySelectorAll('[data-consent-choice]').forEach(button => {
    button.addEventListener('click', () => save(button.dataset.consentChoice));
  });
  dialog.querySelector('[data-consent-save]').addEventListener('click', () => save(optional.checked ? accepted : essential));
  window.addEventListener('storage', event => {
    if (event.key !== key && event.key !== null) return;
    choice = readChoice();
    render();
    syncAnalytics();
  });
  clearLegacyIdentifiers();
  render();
  syncAnalytics();
})();
