// Local-only Editorial Ink theme persistence (UI preference only; never stores auth tokens or session state).
const STORAGE_KEY = "ei-theme";

export function getPreferredTheme() {
    try {
        const stored = window.localStorage.getItem(STORAGE_KEY);
        if (stored === "dark" || stored === "light") {
            return stored;
        }
    } catch {
        // Ignore storage errors (e.g., restricted/private browsing contexts).
    }

    if (typeof window.matchMedia === "function" && window.matchMedia("(prefers-color-scheme: dark)").matches) {
        return "dark";
    }

    return "light";
}

export function applyTheme(isDark, persist = false) {
    const dark = Boolean(isDark);
    const root = document.documentElement;
    root.classList.toggle("ei-dark", dark);
    root.style.colorScheme = dark ? "dark" : "light";

    if (persist) {
        try {
            window.localStorage.setItem(STORAGE_KEY, dark ? "dark" : "light");
        } catch {
            // Ignore storage errors.
        }
    }
}

export function initTheme() {
    const isDark = getPreferredTheme() === "dark";
    applyTheme(isDark, false);
    return isDark;
}
