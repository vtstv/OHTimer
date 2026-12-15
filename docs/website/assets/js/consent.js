/* Only the public landing page is eligible for analytics. */
(() => {
  const eligible = () => location.origin === 'https://ohtimer.murr.li' &&
    location.pathname === '/' && !location.search && !location.hash;
  if (!eligible()) return;
  window.VyrisPublicPage = eligible;
  const widget = document.createElement('script');
  widget.src = 'https://vyris.murr.li/widget.js';
  widget.dataset.site = 'vx_ohtimer';
  widget.async = true;
  document.head.append(widget);
})();
