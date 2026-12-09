const themeKey = 'bow-river-prototype-theme';
let theme = 'system';
try {
  theme = location.protocol === 'file:' ? localStorage.getItem(themeKey) || theme : document.cookie.split('; ').find(value => value.startsWith(themeKey + '='))?.split('=')[1] || theme;
} catch {
  // File previews can restrict persistent storage.
}
document.documentElement.dataset.theme = theme;
document.addEventListener('DOMContentLoaded', () => {
  const select = document.querySelector('#theme');
  select.value = theme;
  select.addEventListener('change', () => {
    document.documentElement.dataset.theme = select.value;
    try {
      if (location.protocol === 'file:') localStorage.setItem(themeKey, select.value);
      else document.cookie = themeKey + '=' + select.value + '; Path=/; Max-Age=31536000; SameSite=Lax';
    } catch {
      // Keep the selected theme for this page.
    }
  });
  const menu = document.querySelector('#menu');
  const close = () => menu.setAttribute('aria-expanded', 'false');
  menu.addEventListener('click', () => {
    menu.setAttribute('aria-expanded', String(menu.getAttribute('aria-expanded') !== 'true'));
  });
  document.querySelector('#main-nav').addEventListener('click', close);
  document.addEventListener('keydown', event => {
    if (event.key === 'Escape' && menu.getAttribute('aria-expanded') === 'true') {
      close();
      menu.focus();
    }
  });
});
