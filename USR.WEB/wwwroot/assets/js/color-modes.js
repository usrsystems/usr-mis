/*! For license information please see color-modes.js.LICENSE.txt */
(() => {
  "use strict";
  const e = () => localStorage.getItem("theme"),
    t = () => {
      const t = e();
      return (
        t ||
        (window.matchMedia("(prefers-color-scheme: dark)").matches
          ? "dark"
          : "light")
      );
    },
    a = (e) => {
      "auto" === e
        ? document.documentElement.setAttribute(
            "data-bs-theme",
            window.matchMedia("(prefers-color-scheme: dark)").matches
              ? "dark"
              : "light"
          )
        : document.documentElement.setAttribute("data-bs-theme", e);
    };
  a(t());
  const r = (e, t = !1) => {
    const a = document.querySelector("#color-mode-theme");
    if (!a) return;
    const r = document.querySelector(`[data-bs-theme-value="${e}"]`);
    document.querySelectorAll("[data-bs-theme-value]").forEach((e) => {
      e.classList.remove("active"), e.setAttribute("aria-pressed", "false");
    }),
      r.classList.add("active"),
      r.setAttribute("aria-pressed", "true");
    const s = r.textContent,
      c = r.dataset.bsThemeValue;
    (a.innerHTML = s), a.setAttribute("aria-label", c), t && a.focus();
  };
  window
    .matchMedia("(prefers-color-scheme: dark)")
    .addEventListener("change", () => {
      const r = e();
      "light" !== r && "dark" !== r && a(t());
    }),
    window.addEventListener("DOMContentLoaded", () => {
      r(t()),
        document.querySelectorAll("[data-bs-theme-value]").forEach((e) => {
          e.addEventListener("click", () => {
            const t = e.getAttribute("data-bs-theme-value");
            ((e) => {
              localStorage.setItem("theme", e);
            })(t),
              a(t),
              r(t, !0);
          });
        });
    });
})();
