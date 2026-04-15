// Theme toggle — persists choice in localStorage and swaps Bootstrap + DevExtreme themes.
(function () {
    const KEY = 'projectdash-theme';
    const root = document.documentElement;

    function apply(theme) {
        root.setAttribute('data-bs-theme', theme);

        const light = document.getElementById('dx-light-theme');
        const dark  = document.getElementById('dx-dark-theme');
        if (light && dark) {
            light.disabled = theme === 'dark';
            dark.disabled  = theme !== 'dark';
        }

        const label = document.getElementById('themeLabel');
        if (label) label.textContent = theme === 'dark' ? 'Light mode' : 'Dark mode';
    }

    const saved = localStorage.getItem(KEY) || 'light';
    apply(saved);

    document.addEventListener('DOMContentLoaded', () => {
        const btn = document.getElementById('themeToggle');
        if (!btn) return;
        btn.addEventListener('click', () => {
            const next = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            localStorage.setItem(KEY, next);
            apply(next);
        });
    });
})();
