/* Only the public landing page is eligible for analytics, with local board-style privacy banner. */
(() => {
  const STORAGE_KEY = 'ohtimer-privacy-v1';
  const eligible = () => location.origin === 'https://ohtimer.murr.li' &&
    location.pathname === '/' && /^(?:\?utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}(?:&utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}){0,5})?$/i.test(location.search) && !location.hash;

  if (eligible()) {
    window.VyrisPublicPage = eligible;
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

  function readChoice() {
    try {
      const val = localStorage.getItem(STORAGE_KEY);
      return val === 'essential' || val === 'analytics' ? val : null;
    } catch {
      return null;
    }
  }

  function writeChoice(choice) {
    try { localStorage.setItem(STORAGE_KEY, choice); } catch {}
  }

  function centralActive() {
    return window.Vyris?.getConsentPolicy?.()?.banner === true;
  }

  function syncUi() {
    const choice = readChoice();
    const central = centralActive();
    const decided = choice !== null;
    banner.hidden = central || decided;
    if (reopen) reopen.hidden = central || !decided;
    checkbox.checked = choice !== 'essential';
  }

  function choose(value) {
    writeChoice(value);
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

  window.addEventListener('vyris:ready', syncUi);
  window.addEventListener('storage', (e) => {
    if (e.key === null || e.key === STORAGE_KEY) syncUi();
  });
  syncUi();
})();
