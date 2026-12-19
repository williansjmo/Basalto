// Basalto web runtime (ES module). Kept intentionally small and dependency-free.
// Generated CSS is served next to this file as basalto.css.

const viewports = new Map();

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

/**
 * Starts reporting scroll position and viewport height of a scrolling element to a .NET reference.
 * @param {HTMLElement} element Scroll container.
 * @param {object} dotNetRef Reference whose OnViewportMetrics(scrollTop, viewportHeight) method receives updates.
 */
export function attachViewport(element, dotNetRef) {
  if (!element || !dotNetRef) {
    return;
  }

  detachViewport(element);

  const notify = () => {
    dotNetRef
      .invokeMethodAsync("OnViewportMetrics", element.scrollTop, element.clientHeight)
      .catch(() => {});
  };

  const onScroll = () => notify();
  element.addEventListener("scroll", onScroll, { passive: true });

  let observer = null;
  if (typeof ResizeObserver !== "undefined") {
    observer = new ResizeObserver(() => notify());
    observer.observe(element);
  }

  viewports.set(element, { onScroll, observer });
  notify();
}

/**
 * Stops viewport notifications for an element.
 * @param {HTMLElement} element Scroll container previously passed to attachViewport.
 */
export function detachViewport(element) {
  const entry = element ? viewports.get(element) : undefined;
  if (!entry) {
    return;
  }

  element.removeEventListener("scroll", entry.onScroll);
  if (entry.observer) {
    entry.observer.disconnect();
  }

  viewports.delete(element);
}

/**
 * Updates the scroll offset of a viewport without animation.
 * @param {HTMLElement} element Scroll container.
 * @param {number} top New scroll top in pixels.
 */
export function scrollViewportTo(element, top) {
  if (element) {
    element.scrollTop = top;
  }
}

/**
 * Moves DOM focus to a rendered data cell without scrolling its container.
 * @param {HTMLElement} viewport Grid scroll container.
 * @param {number} row Zero-based row index.
 * @param {number} column Zero-based column index.
 * @returns {boolean} True when the cell was found and focused.
 */
export function focusCell(viewport, row, column) {
  if (!viewport) {
    return false;
  }

  const cell = viewport.querySelector(`[data-row="${row}"][data-col="${column}"]`);
  if (!cell || typeof cell.focus !== "function") {
    return false;
  }

  cell.focus({ preventScroll: true });
  return true;
}
