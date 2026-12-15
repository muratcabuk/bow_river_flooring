// Google tag with the cookie banner (spec 013). Loaded in <head>, before the tag, only when a tag id
// is configured. It runs Google's setup snippet (the CSP allows no inline script) and loads the tag
// only after the visitor allows it. The answer is kept in a first-party "consent" cookie, which is
// necessary and needs no consent; the server reads it to load the tag directly on later pages.
(function () {
  "use strict";
  var script = document.currentScript;
  var tagId = script && script.getAttribute("data-google-tag");
  if (!tagId) return;

  var COOKIE = "consent";
  var MAX_AGE = 60 * 60 * 24 * 180; // Ask again after about six months.

  window.dataLayer = window.dataLayer || [];
  function gtag() { window.dataLayer.push(arguments); }
  window.gtag = gtag;

  function readChoice() {
    var match = document.cookie.match(/(?:^|;\s*)consent=(granted|denied)(?:;|$)/);
    return match ? match[1] : null;
  }

  // Consent Mode v2: advertising storage is never used; analytics only after the visitor allows it.
  gtag("consent", "default", {
    ad_storage: "denied",
    ad_user_data: "denied",
    ad_personalization: "denied",
    analytics_storage: readChoice() === "granted" ? "granted" : "denied"
  });
  gtag("js", new Date());

  function loadTag() {
    if (document.querySelector("script[data-google-tag-loader]")) return;
    var tag = document.createElement("script");
    tag.async = true;
    tag.src = "https://www.googletagmanager.com/gtm.js?id=" + encodeURIComponent(tagId);
    tag.setAttribute("data-google-tag-loader", "");
    document.head.appendChild(tag);
  }

  function saveChoice(value) {
    var secure = location.protocol === "https:" ? "; Secure" : "";
    document.cookie = COOKIE + "=" + value + "; path=/; max-age=" + MAX_AGE + "; SameSite=Lax" + secure;
  }

  // Google Analytics sets _ga cookies on the widest domain it can; remove them on every level.
  function clearAnalyticsCookies() {
    var parts = location.hostname.split(".");
    var domains = [""];
    for (var i = 0; i < parts.length - 1; i++) domains.push("; domain=." + parts.slice(i).join("."));
    document.cookie.split(";").forEach(function (pair) {
      var name = pair.split("=")[0].trim();
      if (name !== "_ga" && name.indexOf("_ga_") !== 0) return;
      domains.forEach(function (domain) {
        document.cookie = name + "=; path=/; max-age=0" + domain;
      });
    });
  }

  function choose(value) {
    var previous = readChoice();
    saveChoice(value);
    if (value === "granted") {
      gtag("consent", "update", { analytics_storage: "granted" });
      loadTag();
    } else {
      gtag("consent", "update", { analytics_storage: "denied" });
      clearAnalyticsCookies();
      // A tag that already ran keeps its state until the next page; reload so it is really gone.
      if (previous === "granted") location.reload();
    }
  }

  document.addEventListener("DOMContentLoaded", function () {
    var banner = document.querySelector("[data-consent]");
    if (!banner) return;
    var opener = null;

    function measure() {
      document.documentElement.style.setProperty("--consent-block-size", banner.hidden ? "0px" : banner.offsetHeight + "px");
    }

    function show() {
      banner.hidden = false;
      measure();
    }

    function hide() {
      banner.hidden = true;
      measure();
      if (opener) opener.focus();
      opener = null;
    }

    banner.querySelectorAll("[data-consent-choice]").forEach(function (button) {
      button.addEventListener("click", function () {
        choose(button.getAttribute("data-consent-choice"));
        hide();
      });
    });

    document.querySelectorAll("[data-consent-open]").forEach(function (button) {
      button.addEventListener("click", function () {
        opener = button;
        show();
        banner.querySelector("[data-consent-choice]").focus();
      });
    });

    window.addEventListener("resize", measure);
    measure();
  });
})();
