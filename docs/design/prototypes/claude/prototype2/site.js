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
      window.matchMedia("(min-width: 64rem)").addEventListener("change", function (mq) {
        if (mq.matches) setOpen(false);
      });
    }

    // Home: the board covers slide away once the hero photo is ready (CSS hides them under reduced motion).
    var lay = document.querySelector(".lay");
    if (lay) {
      var img = lay.querySelector("img");
      var go = function () { requestAnimationFrame(function () { lay.classList.add("is-in"); }); };
      if (!img || img.complete) go(); else { img.addEventListener("load", go); img.addEventListener("error", go); }
    }

    // Detail: the cross-section layers part slightly when the diagram scrolls into view.
    var layers = document.querySelector(".layers");
    if (layers && "IntersectionObserver" in window && !matchMedia("(prefers-reduced-motion: reduce)").matches) {
      var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (e) { if (e.isIntersecting) { layers.classList.add("is-apart"); io.disconnect(); } });
      }, { threshold: 0.5 });
      io.observe(layers);
    } else if (layers) {
      layers.classList.add("is-apart");
    }
  });
})();
