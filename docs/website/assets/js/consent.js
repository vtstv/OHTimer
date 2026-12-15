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
  let managedReady = false;

  function allowsAnalytics() {
    return !globalPrivacyControl() && (choice === acceptedDnt || (choice === accepted && !doNotTrack()));
  }

  function syncAnalytics() {
    const eligible = openedPublicLanding && publicLanding();
    if (tracker) {
      if (choice === essential && !trackerDenied) {
        tracker.setManagedConsent({ analytics: false });
        trackerDenied = true;
      }
      if (!eligible || !allowsAnalytics() || !managedReady || sent) return;
      if (!tracker.setManagedConsent({ analytics: true, cookies: false, dntExplicit: choice === acceptedDnt })) return;
      trackerDenied = false;
      if (!publicLanding() || !allowsAnalytics()) return;
      sent = true;
      tracker.pageview();
      return;
    }
    if (!eligible || pending) return;

    const script = document.createElement('script');
    script.src = 'https://vyris.murr.li/vyris.js?v=c-7';
    script.crossOrigin = 'anonymous';
    script.referrerPolicy = 'no-referrer';
    script.async = true;
    script.dataset.site = 'vx_ohtimer';
    script.dataset.requireConsent = 'strict';
    script.dataset.consentMode = 'analytics';
    script.dataset.managedEmbed = 'true';
    script.dataset.preloadConsent = 'true';
    script.dataset.autoTrack = 'false';
    script.dataset.cleanUrl = 'true';
    script.dataset.pagePaths = '["/"]';
    script.addEventListener('load', async () => {
      const loaded = window.Vyris;
      if (typeof loaded?.getManagedMode !== 'function' || typeof loaded.setManagedConsent !== 'function') return;
      try { managedReady = (await loaded.getManagedMode()) !== 'off'; } catch { managedReady = false; }
      tracker = loaded;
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
