/**
 * TentoUI Core Interop Layer
 * Provides focus trapping, scroll locking, and accessible boundary management.
 */
const tentoModal = {
  activeModals: [],

  open(container) {
    if (!container) return;

    // Save previous active element to restore later
    const previousActiveElement = document.activeElement;
    this.activeModals.push({ container, previousActiveElement });

    // Lock body scrolling
    document.body.style.overflow = 'hidden';

    const FOCUSABLE_SELECTOR =
      'button:not([disabled]):not([tabindex="-1"]), [href]:not([tabindex="-1"]), input:not([disabled]):not([tabindex="-1"]), select:not([disabled]):not([tabindex="-1"]), textarea:not([disabled]):not([tabindex="-1"]), [tabindex]:not([tabindex="-1"])';

    // Trap focus inside modal
    const focusableElements = container.querySelectorAll(FOCUSABLE_SELECTOR);

    if (focusableElements.length > 0) {
      focusableElements[0].focus();
    } else {
      container.focus();
    }

    const keyHandler = (e) => {
      if (e.key === 'Escape') {
        const closeBtn = container.querySelector('[data-dismiss-key="Escape"], .tento-modal-close, .tento-modal-cancel');
        if (closeBtn && !closeBtn.disabled) {
          e.preventDefault();
          e.stopPropagation();
          closeBtn.click();
          return;
        }
      }

      if (e.key !== 'Tab') return;

      const currentFocusables = container.querySelectorAll(FOCUSABLE_SELECTOR);
      if (currentFocusables.length === 0) {
        e.preventDefault();
        container.focus();
        return;
      }

      const first = currentFocusables[0];
      const last = currentFocusables[currentFocusables.length - 1];

      if (e.shiftKey && document.activeElement === first) {
        last.focus();
        e.preventDefault();
      } else if (!e.shiftKey && document.activeElement === last) {
        first.focus();
        e.preventDefault();
      }
    };

    container._keyHandler = keyHandler;
    container.addEventListener('keydown', keyHandler, true);
  },

  close(container) {
    if (container) {
      if (container._keyHandler) {
        container.removeEventListener('keydown', container._keyHandler, true);
        delete container._keyHandler;
      }

      const index = this.activeModals.findIndex((m) => m.container === container);
      if (index !== -1) {
        const entry = this.activeModals.splice(index, 1)[0];
        if (entry.previousActiveElement && typeof entry.previousActiveElement.focus === 'function') {
          entry.previousActiveElement.focus();
        }
      }
    }

    // Prune any modals whose container was unmounted from the DOM before close() ran
    for (let i = this.activeModals.length - 1; i >= 0; i--) {
      const entry = this.activeModals[i];
      if (!entry.container || !document.contains(entry.container)) {
        if (entry.container && entry.container._keyHandler) {
          entry.container.removeEventListener('keydown', entry.container._keyHandler, true);
          delete entry.container._keyHandler;
        }
        this.activeModals.splice(i, 1);
        if (entry.previousActiveElement && document.contains(entry.previousActiveElement) && typeof entry.previousActiveElement.focus === 'function') {
          entry.previousActiveElement.focus();
        }
      }
    }

    // If no more modals are open, unlock body scrolling
    if (this.activeModals.length === 0) {
      document.body.style.overflow = '';
    }
  }
};

const tentoClipboard = {
  async copy(text) {
    if (typeof navigator !== 'undefined' && navigator.clipboard && typeof navigator.clipboard.writeText === 'function') {
      try {
        await navigator.clipboard.writeText(text);
        return true;
      } catch {
        return false;
      }
    }
    return false;
  }
};

const tentoTour = {
  getTargetRect(selector) {
    if (!selector) return null;
    try {
      const el = document.querySelector(selector);
      if (!el) return null;
      const rect = el.getBoundingClientRect();
      const inView =
        rect.top >= 20 &&
        rect.bottom <= window.innerHeight - 20 &&
        rect.left >= 20 &&
        rect.right <= window.innerWidth - 20;
      if (!inView) {
        el.scrollIntoView({ behavior: 'auto', block: 'center', inline: 'nearest' });
      }
      const updated = el.getBoundingClientRect();
      return {
        left: Math.round(updated.left),
        top: Math.round(updated.top),
        right: Math.round(updated.right),
        bottom: Math.round(updated.bottom),
        width: Math.round(updated.width),
        height: Math.round(updated.height),
        windowWidth: window.innerWidth,
        windowHeight: window.innerHeight
      };
    } catch (e) {
      return null;
    }
  },

  startTracking(selector, dotnetHelper) {
    let currentSelector = selector;
    let disposed = false;

    const handler = () => {
      if (disposed || !dotnetHelper || !currentSelector) return;
      const r = this.getTargetRect(currentSelector);
      if (r) {
        Promise.resolve(dotnetHelper.invokeMethodAsync('OnTargetMoved', r)).catch(() => {});
      }
    };

    if (typeof window !== 'undefined') {
      window.addEventListener('resize', handler);
      window.addEventListener('scroll', handler, true);
    }

    return {
      updateSelector(nextSelector) {
        if (!disposed) {
          currentSelector = nextSelector;
        }
      },
      dispose() {
        if (disposed) return;
        disposed = true;
        if (typeof window !== 'undefined') {
          window.removeEventListener('resize', handler);
          window.removeEventListener('scroll', handler, true);
        }
      }
    };
  },

  stopTracking() {
    // Legacy no-op fallback; callers should dispose the handle returned by startTracking().
  }
};

const tentoAudio = {
  init(audioEl, dotnetHelper) {
    if (!audioEl || !dotnetHelper) return;

    let lastUpdateMs = -Infinity;
    let lastSecond = -1;

    const safeInvoke = (method, ...args) => {
      Promise.resolve(dotnetHelper.invokeMethodAsync(method, ...args)).catch(() => {});
    };

    const onTimeUpdate = () => {
      const currentTime = audioEl.currentTime;
      if (!Number.isFinite(currentTime)) return;
      const now = typeof performance !== 'undefined' ? performance.now() : Date.now();
      const currentSecond = Math.floor(currentTime);
      if (now - lastUpdateMs < 250 && currentSecond === lastSecond) return;
      lastUpdateMs = now;
      lastSecond = currentSecond;
      safeInvoke('OnJsTimeUpdate', currentTime);
    };

    const onLoadedMetadata = () => {
      if (Number.isFinite(audioEl.duration) && audioEl.duration > 0) {
        safeInvoke('OnJsLoadedMetadata', audioEl.duration);
      }
    };

    const onEnded = () => {
      safeInvoke('OnJsEnded');
    };

    const onPlay = () => {
      safeInvoke('OnJsPlayStateChanged', true);
    };

    const onPause = () => {
      safeInvoke('OnJsPlayStateChanged', false);
    };

    audioEl.addEventListener('timeupdate', onTimeUpdate);
    audioEl.addEventListener('loadedmetadata', onLoadedMetadata);
    audioEl.addEventListener('ended', onEnded);
    audioEl.addEventListener('play', onPlay);
    audioEl.addEventListener('pause', onPause);

    audioEl._tentoAudioCleanup = () => {
      audioEl.removeEventListener('timeupdate', onTimeUpdate);
      audioEl.removeEventListener('loadedmetadata', onLoadedMetadata);
      audioEl.removeEventListener('ended', onEnded);
      audioEl.removeEventListener('play', onPlay);
      audioEl.removeEventListener('pause', onPause);
    };

    // If metadata already loaded
    if (Number.isFinite(audioEl.duration) && audioEl.duration > 0) {
      safeInvoke('OnJsLoadedMetadata', audioEl.duration);
    }
  },

  play(audioEl) {
    if (!audioEl) return Promise.resolve();
    try {
      const p = audioEl.play();
      if (p && typeof p.catch === 'function') {
        return p.catch(err => {
          console.warn('TentoUI Audio play warning:', err);
        });
      }
    } catch (e) {
      console.warn('TentoUI Audio play error:', e);
    }
    return Promise.resolve();
  },

  pause(audioEl) {
    if (!audioEl) return;
    try {
      audioEl.pause();
    } catch (e) {
      console.warn('TentoUI Audio operation failed:', e);
    }
  },

  setCurrentTime(audioEl, time) {
    if (!audioEl) return;
    try {
      if (Number.isFinite(time)) {
        audioEl.currentTime = time;
      }
    } catch (e) {
      console.warn('TentoUI Audio operation failed:', e);
    }
  },

  setVolume(audioEl, volume) {
    if (!audioEl) return;
    try {
      audioEl.volume = Math.max(0, Math.min(1, volume));
    } catch (e) {
      console.warn('TentoUI Audio operation failed:', e);
    }
  },

  setPlaybackRate(audioEl, rate) {
    if (!audioEl) return;
    try {
      audioEl.playbackRate = rate;
    } catch (e) {
      console.warn('TentoUI Audio operation failed:', e);
    }
  },

  dispose(audioEl) {
    if (audioEl && audioEl._tentoAudioCleanup) {
      audioEl._tentoAudioCleanup();
      delete audioEl._tentoAudioCleanup;
    }
  }
};

const tentoCommandPalette = {
  _listenerAttached: false,
  _activeCallbacks: new Set(),

  initShortcut() {
    if (this._listenerAttached) return;
    this._listenerAttached = true;

    window.addEventListener('keydown', (e) => {
      if ((e.ctrlKey || e.metaKey) && (e.key === 'k' || e.key === 'K')) {
        e.preventDefault();
        e.stopPropagation();
        for (const cb of this._activeCallbacks) {
          try {
            cb();
          } catch (err) {
            console.error(err);
          }
        }
      }
    }, { capture: true });
  },

  registerCallback(dotNetHelper, methodName) {
    this.initShortcut();
    const cb = () => {
      dotNetHelper.invokeMethodAsync(methodName);
    };
    this._activeCallbacks.add(cb);
    return {
      dispose: () => this._activeCallbacks.delete(cb)
    };
  },

  focusInput(selector) {
    setTimeout(() => {
      const input = document.querySelector(selector || '.tento-command-palette-input');
      if (input) {
        input.focus();
        input.select();
      }
    }, 20);
  }
};

const tentoToc = {
  _observer: null,
  _activeId: null,
  _dotNetHelper: null,

  _scanInternal(dotNetHelper, getObserver, setObserver, setActiveFn) {
    const existing = getObserver();
    if (existing) {
      existing.disconnect();
      setObserver(null);
    }

    const main = typeof document !== 'undefined' ? document.querySelector('main') : null;
    if (!main) return [];

    const items = [];
    const slugCounts = {};

    function makeSlug(text) {
      const base = (text || 'section')
        .toLowerCase()
        .replace(/[^\w\s-]/g, '')
        .trim()
        .replace(/\s+/g, '-');
      if (!slugCounts[base]) {
        slugCounts[base] = 1;
        return base;
      }
      return `${base}-${slugCounts[base]++}`;
    }

    // 1. Interactive PropsPlayground
    const playgrounds = main.querySelectorAll('.tento-props-playground');
    playgrounds.forEach((pg) => {
      const h3 = pg.querySelector('h3');
      const title = h3 ? h3.textContent.trim() : 'Interactive Playground';
      const id = pg.id || makeSlug(title);
      pg.id = id;
      pg.classList.add('scroll-mt-24');
      items.push({ id, title, category: 'playground' });
    });

    // 2. Demo Cards (Examples)
    const demoCards = main.querySelectorAll('.tento-demo-card');
    demoCards.forEach((dc) => {
      const h3 = dc.querySelector('h3');
      if (!h3) return;
      const title = h3.textContent.trim();
      const id = dc.id || makeSlug(title);
      dc.id = id;
      dc.classList.add('scroll-mt-24');
      items.push({ id, title, category: 'example' });
    });

    // 3. API Reference Tables
    const apiTables = main.querySelectorAll('.tento-api-table, .mt-8:has(table)');
    apiTables.forEach((at) => {
      const h3 = at.querySelector('h3');
      if (!h3) return;
      const title = h3.textContent.trim();
      const id = at.id || makeSlug(title);
      at.id = id;
      at.classList.add('scroll-mt-24');
      items.push({ id, title, category: 'api' });
    });

    // 4. Fallback: if no playgrounds, demo cards or API tables, scan h2 and h3
    if (items.length === 0) {
      const headings = main.querySelectorAll('h2, h3');
      headings.forEach((h) => {
        const title = h.textContent.trim();
        if (!title) return;
        const id = h.id || makeSlug(title);
        h.id = id;
        h.classList.add('scroll-mt-24');
        items.push({ id, title, category: h.tagName.toLowerCase() === 'h2' ? 'heading-2' : 'heading-3' });
      });
    }

    // Setup IntersectionObserver for smooth scroll spy
    const observedElements = items.map(item => document.getElementById(item.id)).filter(Boolean);
    if (observedElements.length > 0 && typeof IntersectionObserver !== 'undefined') {
      const observer = new IntersectionObserver((entries) => {
        const visibleEntries = entries.filter(e => e.isIntersecting);
        if (visibleEntries.length > 0) {
          visibleEntries.sort((a, b) => Math.abs(a.boundingClientRect.top - 100) - Math.abs(b.boundingClientRect.top - 100));
          const topEntry = visibleEntries[0];
          setActiveFn(topEntry.target.id);
        }
      }, {
        rootMargin: '-80px 0px -65% 0px',
        threshold: [0, 0.25, 0.5]
      });

      observedElements.forEach(el => observer.observe(el));
      setObserver(observer);
    }

    return items;
  },

  _applyActiveItem(id, dotNetHelper) {
    if (typeof document !== 'undefined') {
      const links = document.querySelectorAll('.tento-toc-item');
      links.forEach(link => {
        const targetId = link.getAttribute('data-target-id');
        const isTarget = targetId === id;
        link.classList.toggle('text-primary-600', isTarget);
        link.classList.toggle('dark:text-primary-400', isTarget);
        link.classList.toggle('font-semibold', isTarget);
        link.classList.toggle('border-primary-500', isTarget);
        link.classList.toggle('text-slate-500', !isTarget);
        link.classList.toggle('dark:text-slate-400', !isTarget);
        link.classList.toggle('border-transparent', !isTarget);
      });
    }

    if (dotNetHelper) {
      Promise.resolve(dotNetHelper.invokeMethodAsync('OnActiveSectionChanged', id)).catch(() => {});
    }
  },

  create(dotNetHelper) {
    let observer = null;
    let activeId = null;
    let disposed = false;

    const setActive = (id) => {
      if (disposed || activeId === id) return;
      activeId = id;
      tentoToc._applyActiveItem(id, dotNetHelper);
    };

    return {
      scan() {
        if (disposed) return [];
        return tentoToc._scanInternal(
          dotNetHelper,
          () => observer,
          (o) => { observer = o; },
          setActive
        );
      },
      scrollTo(id) {
        if (disposed || typeof document === 'undefined') return;
        const el = document.getElementById(id);
        if (el) {
          el.scrollIntoView({ behavior: 'smooth', block: 'start' });
          setActive(id);
        }
      },
      dispose() {
        if (disposed) return;
        disposed = true;
        if (observer) {
          observer.disconnect();
          observer = null;
        }
      }
    };
  },

  scan(dotNetHelper) {
    this._dotNetHelper = dotNetHelper;
    return this._scanInternal(
      dotNetHelper,
      () => this._observer,
      (o) => { this._observer = o; },
      (id) => this.setActiveItem(id)
    );
  },

  setActiveItem(id) {
    if (this._activeId === id) return;
    this._activeId = id;
    this._applyActiveItem(id, this._dotNetHelper);
  },

  scrollTo(id) {
    if (typeof document === 'undefined') return;
    const el = document.getElementById(id);
    if (el) {
      el.scrollIntoView({ behavior: 'smooth', block: 'start' });
      this.setActiveItem(id);
    }
  },

  cleanup() {
    if (this._observer) {
      this._observer.disconnect();
      this._observer = null;
    }
    this._dotNetHelper = null;
  }
};

const tentoTheme = {
  sync(isDark) {
    if (typeof document === 'undefined') return;
    document.documentElement.classList.toggle('dark', isDark);
    if (document.body) {
      document.body.classList.toggle('dark', isDark);
    }
    document.documentElement.setAttribute('data-theme', isDark ? 'dark' : 'light');
  },

  watchSystemTheme(dotNetRef, methodName) {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
      return {
        matches: false,
        dispose() {}
      };
    }

    const mq = window.matchMedia('(prefers-color-scheme: dark)');
    const notify = (matches) => {
      if (dotNetRef && methodName) {
        dotNetRef.invokeMethodAsync(methodName, !!matches).catch(() => {});
      }
    };

    const handler = (e) => notify(e.matches);

    if (typeof mq.addEventListener === 'function') {
      mq.addEventListener('change', handler);
    } else if (typeof mq.addListener === 'function') {
      mq.addListener(handler);
    }

    queueMicrotask(() => notify(mq.matches));

    return {
      matches: !!mq.matches,
      dispose() {
        if (typeof mq.removeEventListener === 'function') {
          mq.removeEventListener('change', handler);
        } else if (typeof mq.removeListener === 'function') {
          mq.removeListener(handler);
        }
      }
    };
  }
};

// Expose to globalThis and window for standard script tag usage
if (typeof globalThis !== 'undefined') {
  globalThis.tentoTheme = tentoTheme;
  globalThis.tentoModal = tentoModal;
  globalThis.tentoClipboard = tentoClipboard;
  globalThis.tentoTour = tentoTour;
  globalThis.tentoAudio = tentoAudio;
  globalThis.tentoCommandPalette = tentoCommandPalette;
  globalThis.tentoToc = tentoToc;
}

if (typeof window !== 'undefined') {
  window.tentoTheme = tentoTheme;
  window.tentoModal = tentoModal;
  window.tentoClipboard = tentoClipboard;
  window.tentoTour = tentoTour;
  window.tentoAudio = tentoAudio;
  window.tentoCommandPalette = tentoCommandPalette;
  window.tentoToc = tentoToc;

  // Auto-register capture-phase prevention for Ctrl+K
  tentoCommandPalette.initShortcut();
}

export { tentoTheme, tentoModal, tentoClipboard, tentoTour, tentoAudio, tentoCommandPalette, tentoToc };
