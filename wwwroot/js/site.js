// Menu móvel e submenus
const burger = document.querySelector('.burger');
burger?.addEventListener('click', () => {
  const open = burger.getAttribute('aria-expanded') !== 'true';
  burger.setAttribute('aria-expanded', open);
  document.getElementById('nav').classList.toggle('open', open);
});
document.querySelectorAll('.sub-toggle').forEach(b => b.addEventListener('click', () => {
  const open = b.parentElement.classList.toggle('open');
  b.setAttribute('aria-expanded', open);
}));
document.addEventListener('keydown', e => {
  if (e.key !== 'Escape') return;
  document.querySelectorAll('details.menu[open]').forEach(d => d.open = false);
  document.activeElement?.blur();
});
document.addEventListener('click', e => {
  document.querySelectorAll('details.menu[open]').forEach(d => { if (!d.contains(e.target)) d.open = false; });
});

// Filtro instantâneo (paragens, documentos), sem acentos
const plain = s => s.normalize('NFD').replace(/\p{M}/gu, '').toLowerCase();
document.querySelectorAll('[data-filter]').forEach(input => input.addEventListener('input', () => {
  const target = document.querySelector(input.dataset.filter);
  const words = plain(input.value).split(/\s+/).filter(Boolean);
  let visible = 0;
  target.querySelectorAll('[data-item]').forEach(item => {
    const text = plain(item.dataset.item);
    item.hidden = !words.every(w => text.includes(w));
    if (!item.hidden) visible++;
  });
  const empty = target.parentElement.querySelector('.empty');
  if (empty) empty.hidden = visible > 0;
}));
