/* OHTimer landing-page analytics, gated independently of site preferences. */
(() => {
  'use strict';
  const key = 'ohtimer-analytics-choice';
  const banner = document.getElementById('site-consent');
  const dialog = document.getElementById('site-consent-dialog');
  const optional = document.getElementById('site-consent-analytics');
  const accepted = 'accepted';
  const acceptedDnt = 'accepted-dnt';
  const essential = 'essential';
  if (!banner || !dialog || !optional) return;

  const readChoice = () => {
    try {
      const value = localStorage.getItem(key);
      return value === accepted || value === acceptedDnt || value === essential ? value : null;
    } catch { return null; }
  };

  const globalPrivacyControl = () => navigator.globalPrivacyControl === true;
  const doNotTrack = () => [navigator.doNotTrack, navigator.msDoNotTrack, window.doNotTrack]
    .some(value => value === '1' || value === 'yes');
  const publicLanding = () => location.origin === 'https://ohtimer.murr.li' &&
    location.pathname === '/' && !location.search && !location.hash;
  const openedPublicLanding = publicLanding();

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
  let tracker = null;
  let sent = false;
  let trackerDenied = false;

  function allowsAnalytics() {
    return !globalPrivacyControl() && (choice === acceptedDnt || (choice === accepted && !doNotTrack()));
  }

  function canSend() {
    return openedPublicLanding && publicLanding() && allowsAnalytics();
  }

  function syncAnalytics() {
    if (!allowsAnalytics()) {
      if (tracker && !trackerDenied) {
        tracker.setConsent('denied');
        trackerDenied = true;
      }
      return;
    }
    if (!canSend() || sent) return;
    if (tracker) {
      tracker.setConsent({ analytics: true, cookies: false });
      trackerDenied = false;
      if (!canSend()) return;
      sent = true;
      tracker.pageview();
      return;
    }
    if (pending) return;

    const script = document.createElement('script');
    script.src = 'https://vyris.murr.li/vyris.js?v=c-4';
    script.referrerPolicy = 'no-referrer';
    script.async = true;
    script.dataset.site = 'vx_ohtimer';
    script.dataset.cookieFree = 'true';
    script.dataset.requireConsent = 'strict';
    script.dataset.consentMode = 'analytics';
    script.dataset.autoTrack = 'false';
    if (choice === acceptedDnt) script.dataset.dnt = 'false';
    script.addEventListener('load', () => {
      tracker = window.Vyris;
      syncAnalytics();
    }, { once: true });
    script.addEventListener('error', () => {
      pending = null;
      script.remove();
    }, { once: true });
    pending = script;
    document.head.append(script);
  }

  function render() {
    const blocked = globalPrivacyControl();
    banner.hidden = choice !== null && !(choice === accepted && doNotTrack() && !blocked);
    optional.disabled = blocked;
    optional.checked = allowsAnalytics();
    document.querySelectorAll('[data-consent-blocked]').forEach(node => { node.hidden = !blocked; });
    banner.querySelector('[data-consent-choice="accepted"]').disabled = blocked;
  }

  function save(next) {
    choice = next === accepted && !globalPrivacyControl() ? (doNotTrack() ? acceptedDnt : accepted) : essential;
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
