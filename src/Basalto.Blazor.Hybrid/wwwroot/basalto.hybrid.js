// Basalto Blazor Hybrid bridge runtime (ES module). Dependency-free by design.
// Hosts provide an optional `window.basaltoHost` adapter:
//   getState(): HostState | Promise<HostState>       // initial state (optional)
//   subscribe(listener: (state: HostState) => void)  // returns an unsubscribe function (optional)
//   requestBack(): boolean | Promise<boolean>        // navigate back in the host (optional)
// HostState: { theme, safeArea: { top, right, bottom, left }, canGoBack, motion }

const STATE_METHOD = "OnHostStateChanged";
const REDUCED_MOTION_VARIABLES = [
  "--bsl-motion-duration-instant",
  "--bsl-motion-duration-fast",
  "--bsl-motion-duration-normal",
  "--bsl-motion-duration-slow",
  "--bsl-motion-duration-emphasized",
];

let destination = null;
let unsubscribe = null;

function getAdapter() {
  const candidate = globalThis.basaltoHost;
  return candidate && typeof candidate === "object" ? candidate : null;
}

function normalizeTheme(value) {
  return value === "light" || value === "dark" || value === "high-contrast" || value === "system"
    ? value
    : "system";
}

function normalizeMotion(value) {
  return value === "reduced" ? "reduced" : "full";
}

function normalizeLength(value) {
  const number = Number(value);
  return Number.isFinite(number) && number > 0 ? number : 0;
}

function normalizeState(value) {
  const state = value && typeof value === "object" ? value : {};
  const area = state.safeArea && typeof state.safeArea === "object" ? state.safeArea : {};
  return {
    theme: normalizeTheme(state.theme),
    safeArea: {
      top: normalizeLength(area.top),
      right: normalizeLength(area.right),
      bottom: normalizeLength(area.bottom),
      left: normalizeLength(area.left),
    },
    canGoBack: state.canGoBack === true,
    motion: normalizeMotion(state.motion),
  };
}

async function readState(adapter) {
  if (adapter && typeof adapter.getState === "function") {
    return normalizeState(await adapter.getState());
  }

  const reducedMotion =
    typeof globalThis.matchMedia === "function" &&
    globalThis.matchMedia("(prefers-reduced-motion: reduce)").matches;

  return normalizeState({
    theme: "system",
    motion: reducedMotion ? "reduced" : "full",
  });
}

/**
 * Connects the .NET host to the JavaScript adapter and returns the normalized initial state.
 * @param {object} dotNetReference Reference used to call back into .NET.
 */
export async function connect(dotNetReference) {
  disconnect();
  destination = dotNetReference;
  const adapter = getAdapter();
  const state = await readState(adapter);

  if (adapter && typeof adapter.subscribe === "function") {
    const dispose = adapter.subscribe((next) => {
      const normalized = normalizeState(next);
      if (destination && typeof destination.invokeMethodAsync === "function") {
        destination
          .invokeMethodAsync(
            STATE_METHOD,
            normalized.theme,
            normalized.safeArea.top,
            normalized.safeArea.right,
            normalized.safeArea.bottom,
            normalized.safeArea.left,
            normalized.canGoBack,
            normalized.motion,
          )
          .catch(() => {
            // The .NET side may already be disposed during WebView teardown.
          });
      }
    });
    if (typeof dispose === "function") {
      unsubscribe = dispose;
    }
  }

  return state;
}

/** Unsubscribes from the host adapter. */
export function disconnect() {
  if (typeof unsubscribe === "function") {
    try {
      unsubscribe();
    } catch {
      // The host may have torn down the adapter already.
    }
  }

  unsubscribe = null;
  destination = null;
}

/**
 * Asks the host to navigate back, degrading to browser history when no adapter handles it.
 * @returns {Promise<boolean>} Whether a back navigation was triggered.
 */
export async function requestBack() {
  const adapter = getAdapter();
  if (adapter && typeof adapter.requestBack === "function") {
    return (await adapter.requestBack()) === true;
  }

  if (
    globalThis.history &&
    typeof globalThis.history.back === "function" &&
    Number(globalThis.history.length) > 1
  ) {
    globalThis.history.back();
    return true;
  }

  return false;
}

/**
 * Applies safe area, motion and back-navigation state to the document root.
 * @param {string} theme Theme name.
 * @param {number} top Top safe area inset in pixels.
 * @param {number} right Right safe area inset in pixels.
 * @param {number} bottom Bottom safe area inset in pixels.
 * @param {number} left Left safe area inset in pixels.
 * @param {boolean} canGoBack Whether the host can navigate back.
 * @param {string} motion Motion preference name.
 */
export function applyHostState(theme, top, right, bottom, left, canGoBack, motion) {
  const state = normalizeState({
    theme,
    safeArea: { top, right, bottom, left },
    canGoBack,
    motion,
  });
  const root = globalThis.document && globalThis.document.documentElement;
  if (!root) {
    return;
  }

  root.style.setProperty("--bsl-safe-area-top", `${state.safeArea.top}px`);
  root.style.setProperty("--bsl-safe-area-right", `${state.safeArea.right}px`);
  root.style.setProperty("--bsl-safe-area-bottom", `${state.safeArea.bottom}px`);
  root.style.setProperty("--bsl-safe-area-left", `${state.safeArea.left}px`);
  root.setAttribute("data-bsl-can-go-back", state.canGoBack ? "true" : "false");

  if (state.motion === "reduced") {
    root.setAttribute("data-bsl-motion", "reduced");
    for (const variable of REDUCED_MOTION_VARIABLES) {
      root.style.setProperty(variable, "0ms");
    }
  } else {
    root.removeAttribute("data-bsl-motion");
    for (const variable of REDUCED_MOTION_VARIABLES) {
      root.style.removeProperty(variable);
    }
  }
}
