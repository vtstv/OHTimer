/* Only the public landing page is eligible for analytics, with local board-style privacy banner. */
(() => {
  const STORAGE_KEY = 'ohtimer-privacy-v1';
  const VERSION_KEY = STORAGE_KEY + ':policy';
  const eligible = () => location.origin === 'https://ohtimer.murr.li' &&
    location.pathname === '/' && /^(?:\?utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}(?:&utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}){0,5})?$/i.test(location.search) && !location.hash;

  function readChoice() {
    try {
      if (localStorage.getItem('vyris_optout') === '1' || localStorage.getItem('vyris_consent') === 'denied') {
        return 'essential';
      }
      const val = localStorage.getItem(STORAGE_KEY);
      return val === 'essential' || val === 'analytics' ? val : null;
    } catch {
      return null;
    }
  }

  function readVersion() {
    try {
      return localStorage.getItem(VERSION_KEY);
    } catch {
      return null;
    }
  }

  function hasGpc() {
    return navigator.globalPrivacyControl === true;
  }

  let pendingExplicit = false;

  if (eligible()) {
    window.VyrisPublicPage = eligible;
    window.VyrisCMPConsent = () => {
      const current = readChoice();
      if (current === 'essential') return { analytics: false, cookies: false, replay: false };
      const version = window.Vyris?.getConsentPolicy?.()?.version;
      if (current !== 'analytics' || hasGpc() || !version) return undefined;
      return { analytics: true, cookies: false, replay: false, version: readVersion() ?? undefined };
    };
    const widget = document.createElement('script');
    widget.src = 'https://vyris.murr.li/widget.js';
    widget.dataset.site = 'vx_ohtimer';
    widget.referrerPolicy = 'no-referrer';
    widget.crossOrigin = 'anonymous';
    widget.async = true;
    document.head.append(widget);
  }

  const banner = document.getElementById('site-consent');
  const dialog = document.getElementById('site-consent-settings');
  const checkbox = document.getElementById('site-consent-analytics');
  const reopen = document.querySelector('[data-vyris-privacy-settings]');
  if (!banner || !dialog || !checkbox) return;

  function writeChoice(choice, version) {
    try {
      if (choice === 'analytics') {
        localStorage.removeItem('vyris_optout');
        if (localStorage.getItem('vyris_consent') === 'denied') localStorage.removeItem('vyris_consent');
      }
      localStorage.setItem(STORAGE_KEY, choice);
      if (choice === 'analytics' && version) {
        localStorage.setItem(VERSION_KEY, version);
        pendingExplicit = false;
      } else {
        localStorage.removeItem(VERSION_KEY);
        pendingExplicit = choice === 'analytics';
      }
    } catch {
      pendingExplicit = choice === 'analytics' && !version;
    }
  }

  function syncUi(fromReady = false) {
    const policy = window.Vyris?.getConsentPolicy?.();
    const version = policy?.version;
    if (fromReady && pendingExplicit && readChoice() === 'analytics' && version) {
      pendingExplicit = false;
      try { localStorage.setItem(VERSION_KEY, version); } catch {}
      window.dispatchEvent(new CustomEvent('vyris:cmp-consent-changed', { detail: { explicit: true } }));
    } else if (fromReady) {
      window.dispatchEvent(new Event('vyris:cmp-consent-changed'));
    }
    const choice = readChoice();
    const central = policy?.banner === true;
    const decided = choice === 'essential' || (
      choice === 'analytics' && (!version || readVersion() === version || pendingExplicit)
    );
    banner.hidden = central || decided;
    if (reopen) reopen.hidden = central || !decided;
    checkbox.checked = choice !== 'essential';
  }

  function choose(value) {
    const version = window.Vyris?.getConsentPolicy?.()?.version;
    writeChoice(value, version);
    window.dispatchEvent(new CustomEvent('vyris:cmp-consent-changed', { detail: { explicit: true } }));
    if (dialog.open) dialog.close();
    syncUi();
  }

  function openSettings() {
    checkbox.checked = readChoice() !== 'essential';
    if (typeof dialog.showModal === 'function') {
      if (!dialog.open) dialog.showModal();
    } else {
      dialog.setAttribute('open', '');
    }
  }

  banner.querySelector('[data-action="settings"]')?.addEventListener('click', openSettings);
  banner.querySelector('[data-action="essential"]')?.addEventListener('click', () => choose('essential'));
  banner.querySelector('[data-action="accept"]')?.addEventListener('click', () => choose('analytics'));
  reopen?.addEventListener('click', openSettings);
  dialog.querySelector('[data-action="cancel"]')?.addEventListener('click', () => {
    if (typeof dialog.close === 'function') dialog.close();
    else dialog.removeAttribute('open');
  });
  dialog.querySelector('[data-action="save"]')?.addEventListener('click', () => choose(checkbox.checked ? 'analytics' : 'essential'));

  window.addEventListener('vyris:ready', () => syncUi(true));
  window.addEventListener('storage', (e) => {
    if (e.key === null || e.key === STORAGE_KEY || e.key === VERSION_KEY || e.key === 'vyris_optout' || e.key === 'vyris_consent') {
      syncUi();
      window.dispatchEvent(new Event('vyris:cmp-consent-changed'));
    }
  });
  syncUi();
  window.dispatchEvent(new Event('vyris:cmp-consent-changed'));
})();
