(() => {
 const input = document.getElementById('keyword');
 const list = document.getElementById('smartSuggestions');
 if (!input || !list) return;
 let timer;
 input.addEventListener('input', () => {
  clearTimeout(timer);
  const term = input.value.trim();
  if (term.length < 2) { list.replaceChildren(); return; }
  timer = setTimeout(async () => {
   try {
    const response = await fetch(`/SmartSearch/Suggestions?term=${encodeURIComponent(term)}`);
    if (!response.ok) return;
    const values = await response.json();
    list.replaceChildren(...values.map(value => { const option=document.createElement('option'); option.value=value; return option; }));
   } catch { /* Search still works if suggestions are unavailable. */ }
  }, 180);
 });
})();
