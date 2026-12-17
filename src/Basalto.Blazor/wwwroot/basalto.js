// Basalto web runtime (ES module). Kept intentionally small and dependency-free.
// Generated CSS is served next to this file as basalto.css.

/**
 * Applies a theme to the document root.
 * @param {"light"|"dark"|"high-contrast"|"system"} theme Requested theme.
 */
export function setTheme(theme) {
  const root = document.documentElement;
  if (theme === "light" || theme === "dark" || theme === "high-contrast") {
    root.setAttribute("data-bsl-theme", theme);
  } else {
    root.removeAttribute("data-bsl-theme");
  }
}
