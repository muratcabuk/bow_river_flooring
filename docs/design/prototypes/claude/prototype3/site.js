// Prototype behaviour: theme preference, mobile menu and the page's single motion moment.
// Loaded synchronously in <head> so the saved theme is applied before first paint (no flash).
// Production note: the server will render <html data-theme> from the cookie instead.
(function () {
  "use strict";
  var KEY = "theme";
  var root = document.documentElement;
  root.classList.add("js");

  function readPref() {
    var m = document.cookie.match(/(?:^|; )theme=(light|dark|system)/);
    if (m) return m[1];
    try { return localStorage.getItem(KEY) || "system"; } catch (e) { return "system"; }
  }
  function applyPref(pref) {
    if (pref === "light" || pref === "dark") root.setAttribute("data-theme", pref);
    else root.removeAttribute("data-theme");
  }
  function savePref(pref) {
    // A first-party, necessary cookie (no consent needed). file:// previews fall back to storage.
    if (location.protocol.indexOf("http") === 0) {
      document.cookie = "theme=" + pref + "; path=/; max-age=31536000; SameSite=Lax";
    }
    try { localStorage.setItem(KEY, pref); } catch (e) { /* storage unavailable */ }
  }

  applyPref(readPref());

  document.addEventListener("DOMContentLoaded", function () {
    // Theme radios (there may be one group in the header and one in the mobile menu).
    var pref = readPref();
    document.querySelectorAll('input[name^="theme"]').forEach(function (input) {
      input.checked = input.value === pref;
      input.addEventListener("change", function () {
        if (!input.checked) return;
        applyPref(input.value);
        savePref(input.value);
        document.querySelectorAll('input[name^="theme"]').forEach(function (other) {
          other.checked = other.value === input.value;
        });
      });
    });

    // Mobile menu: a disclosure button controlling a panel; Escape closes and returns focus.
    var toggle = document.querySelector("[data-menu-toggle]");
    var panel = toggle && document.getElementById(toggle.getAttribute("aria-controls"));
    if (toggle && panel) {
      var setOpen = function (open) {
        toggle.setAttribute("aria-expanded", String(open));
        toggle.setAttribute("aria-label", open ? "Close menu" : "Open menu");
        panel.hidden = !open;
        toggle.querySelector("[data-icon-open]").hidden = open;
        toggle.querySelector("[data-icon-close]").hidden = !open;
      };
      toggle.addEventListener("click", function () {
        setOpen(toggle.getAttribute("aria-expanded") !== "true");
      });
      document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && toggle.getAttribute("aria-expanded") === "true") {
          setOpen(false);
          toggle.focus();
        }
      });
      window.matchMedia("(min-width: 80rem)").addEventListener("change", function (mq) {
        if (mq.matches) setOpen(false);
      });
    }

    // Home slideshow: crossfade every few seconds. WCAG 2.2.2: a visible Pause control, and autoplay
    // stops while the pointer or keyboard focus is on it, when the tab is hidden, and for reduced motion.
    var slider = document.querySelector("[data-slider]");
    var controls = document.querySelector("[data-slider-controls]");
    if (slider && controls) {
      var slides = slider.querySelectorAll("[data-slide]");
      var dots = controls.querySelectorAll(".slider-dots li");
      var status = controls.querySelector("[data-slider-status]");
      var toggleBtn = controls.querySelector("[data-slider-toggle]");
      var reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
      var current = 0, timer = null, held = false, stopped = reduce;
      var INTERVAL = 7000;

      var label = function (i) { return slides[i].getAttribute("aria-label").replace(/^\d+ of \d+: /, ""); };
      var show = function (i, announce) {
        current = (i + slides.length) % slides.length;
        slides.forEach(function (s, n) {
          var on = n === current;
          s.classList.toggle("is-active", on);
          if (on) s.removeAttribute("aria-hidden"); else s.setAttribute("aria-hidden", "true");
        });
        dots.forEach(function (d, n) { d.classList.toggle("is-active", n === current); });
        if (announce) status.textContent = "Photo " + (current + 1) + " of " + slides.length + ": " + label(current);
      };
      var schedule = function () {
        clearInterval(timer); timer = null;
        if (!stopped && !held && !document.hidden) timer = setInterval(function () { show(current + 1, false); }, INTERVAL);
      };
      var setStopped = function (value) {
        stopped = value;
        toggleBtn.setAttribute("aria-label", stopped ? "Play slideshow" : "Pause slideshow");
        toggleBtn.querySelector("[data-icon-pause]").hidden = stopped;
        toggleBtn.querySelector("[data-icon-play]").hidden = !stopped;
        schedule();
      };

      controls.querySelector("[data-slider-prev]").addEventListener("click", function () { show(current - 1, true); schedule(); });
      controls.querySelector("[data-slider-next]").addEventListener("click", function () { show(current + 1, true); schedule(); });
      toggleBtn.addEventListener("click", function () { setStopped(!stopped); });
      [slider].forEach(function (el) { // controls live inside the slider, so one listener covers both
        el.addEventListener("mouseenter", function () { held = true; schedule(); });
        el.addEventListener("mouseleave", function () { held = false; schedule(); });
        el.addEventListener("focusin", function () { held = true; schedule(); });
        el.addEventListener("focusout", function () { held = false; schedule(); });
      });
      document.addEventListener("visibilitychange", schedule);

      // Horizontal swipe on touch screens; vertical scrolling is left to the browser (touch-action: pan-y).
      var startX = null;
      slider.addEventListener("pointerdown", function (e) { if (e.pointerType !== "mouse") startX = e.clientX; });
      slider.addEventListener("pointerup", function (e) {
        if (startX === null) return;
        var dx = e.clientX - startX; startX = null;
        if (Math.abs(dx) < 40) return;
        var forward = (dx < 0) !== (document.dir === "rtl");
        show(current + (forward ? 1 : -1), true); schedule();
      });
      slider.addEventListener("pointercancel", function () { startX = null; });

      show(0, false);
      setStopped(stopped);
    }

    // Home hero reveal: runs once after the hero image is ready; skipped under reduced motion via CSS.
    var hero = document.querySelector(".reveal-hero");
    if (hero) {
      var img = hero.querySelector("img");
      var go = function () { requestAnimationFrame(function () { hero.classList.add("is-in"); }); };
      if (!img || img.complete) go(); else { img.addEventListener("load", go); img.addEventListener("error", go); }
    }
  });
})();
