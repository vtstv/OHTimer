/* Only the public landing page is eligible for analytics. */
(() => {
  const eligible = () => location.origin === 'https://ohtimer.murr.li' &&
    location.pathname === '/' && /^(?:\?utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}(?:&utm_(?:source|medium|campaign|term|content|id)=[a-z0-9._~%+-]{1,128}){0,5})?$/i.test(location.search) && !location.hash;
  if (!eligible()) return;
  window.VyrisPublicPage = eligible;
  const widget = document.createElement('script');
  widget.src = 'https://vyris.murr.li/widget.js';
  widget.dataset.site = 'vx_ohtimer';
  widget.referrerPolicy = 'no-referrer';
  widget.crossOrigin = 'anonymous';
  widget.async = true;
  document.head.append(widget);
})();
