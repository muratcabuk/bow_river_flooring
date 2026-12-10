// Client behaviour for the public site: theme switch, mobile menu, home slideshow and hero reveal.
// The server renders <html data-theme> from the theme cookie, so no theme logic runs before paint.
// Loaded in <head> without defer only to set the .js class before first paint: entrance animations
// are gated on it, so content is never hidden when JavaScript is unavailable.
(function () {
  "use strict";
  var root = document.documentElement;
  root.classList.add("js");

  var THEMES = ["light", "dark", "system"];

  function applyTheme(pref) {
    if (pref === "light" || pref === "dark") root.setAttribute("data-theme", pref);
    else root.removeAttribute("data-theme");
  }

  function saveTheme(pref) {
    // A first-party, necessary cookie (no consent needed); the server reads it on the next request.
    var secure = location.protocol === "https:" ? "; Secure" : "";
    document.cookie = "theme=" + pref + "; path=/; max-age=31536000; SameSite=Lax" + secure;
  }

  function initTheme() {
    var inputs = document.querySelectorAll("input[data-theme-option]");
    inputs.forEach(function (input) {
      input.addEventListener("change", function () {
        if (!input.checked || THEMES.indexOf(input.value) < 0) return;
        applyTheme(input.value);
        saveTheme(input.value);
        // Keep the header and mobile menu groups in step.
        inputs.forEach(function (other) { other.checked = other.value === input.value; });
      });
    });
  }

  // Mobile menu: a disclosure button controlling a panel; Escape closes it and returns focus.
  function initMenu() {
    var toggle = document.querySelector("[data-menu-toggle]");
    var panel = toggle && document.getElementById(toggle.getAttribute("aria-controls"));
    if (!toggle || !panel) return;
    var setOpen = function (open) {
      toggle.setAttribute("aria-expanded", String(open));
      toggle.setAttribute("aria-label", open ? toggle.getAttribute("data-label-close") : toggle.getAttribute("data-label-open"));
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
  // The server renders every slide, so without JavaScript the first photo simply stays.
  function initSlider() {
    var slider = document.querySelector("[data-slider]");
    var controls = slider && slider.querySelector("[data-slider-controls]");
    if (!slider || !controls) return;
    var slides = slider.querySelectorAll("[data-slide]");
    var dots = controls.querySelectorAll(".slider-dots li");
    var status = controls.querySelector("[data-slider-status]");
    var toggleBtn = controls.querySelector("[data-slider-toggle]");
    var reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    var current = 0, timer = null, held = false, stopped = reduce;
    var interval = Number(slider.getAttribute("data-interval")) || 7000;

    var show = function (i, announce) {
      current = (i + slides.length) % slides.length;
      slides.forEach(function (s, n) {
        var on = n === current;
        s.classList.toggle("is-active", on);
        if (on) s.removeAttribute("aria-hidden"); else s.setAttribute("aria-hidden", "true");
      });
      dots.forEach(function (d, n) { d.classList.toggle("is-active", n === current); });
      if (announce) status.textContent = slides[current].getAttribute("data-announce");
    };
    var schedule = function () {
      clearInterval(timer); timer = null;
      if (!stopped && !held && !document.hidden) timer = setInterval(function () { show(current + 1, false); }, interval);
    };
    var setStopped = function (value) {
      stopped = value;
      toggleBtn.setAttribute("aria-label", stopped ? toggleBtn.getAttribute("data-label-play") : toggleBtn.getAttribute("data-label-pause"));
      toggleBtn.querySelector("[data-icon-pause]").hidden = stopped;
      toggleBtn.querySelector("[data-icon-play]").hidden = !stopped;
      schedule();
    };

    controls.querySelector("[data-slider-prev]").addEventListener("click", function () { show(current - 1, true); schedule(); });
    controls.querySelector("[data-slider-next]").addEventListener("click", function () { show(current + 1, true); schedule(); });
    toggleBtn.addEventListener("click", function () { setStopped(!stopped); });
    // The controls live inside the slider, so these listeners cover both.
    slider.addEventListener("mouseenter", function () { held = true; schedule(); });
    slider.addEventListener("mouseleave", function () { held = false; schedule(); });
    slider.addEventListener("focusin", function () { held = true; schedule(); });
    slider.addEventListener("focusout", function () { held = false; schedule(); });
    document.addEventListener("visibilitychange", schedule);

    // Horizontal swipe on touch screens; vertical scrolling stays with the browser (touch-action: pan-y).
    var startX = null;
    slider.addEventListener("pointerdown", function (e) { if (e.pointerType !== "mouse") startX = e.clientX; });
    slider.addEventListener("pointerup", function (e) {
      if (startX === null) return;
      var dx = e.clientX - startX; startX = null;
      if (Math.abs(dx) < 40) return;
      var forward = (dx < 0) !== (root.dir === "rtl");
      show(current + (forward ? 1 : -1), true); schedule();
    });
    slider.addEventListener("pointercancel", function () { startX = null; });

    show(0, false);
    setStopped(stopped);
  }

  // Home hero reveal: runs once the first photo is ready; CSS skips it under reduced motion.
  function initHeroReveal() {
    var hero = document.querySelector(".reveal-hero");
    if (!hero) return;
    var img = hero.querySelector("img");
    var go = function () { requestAnimationFrame(function () { hero.classList.add("is-in"); }); };
    if (!img || img.complete) go(); else { img.addEventListener("load", go); img.addEventListener("error", go); }
  }

  // Before and after (spec 010): the server renders both photos side by side and a hidden range
  // control; here they are stacked and the range moves the divider.
  function initCompare() {
    document.querySelectorAll("[data-compare]").forEach(function (figure) {
      var control = figure.querySelector(".compare-control");
      var range = control && control.querySelector("input[type=range]");
      if (!range) return;
      var update = function () {
        figure.style.setProperty("--pos", range.value + "%");
        range.setAttribute("aria-valuetext", range.value + "% before, " + (100 - range.value) + "% after");
      };
      range.addEventListener("input", update);
      update();
      control.hidden = false;
      figure.classList.add("is-live");
    });
  }

  document.addEventListener("DOMContentLoaded", function () {
    initTheme();
    initMenu();
    initSlider();
    initHeroReveal();
    initCompare();
  });
})();
