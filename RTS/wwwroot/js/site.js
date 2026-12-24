(() => {
  const root = document.documentElement;
  const header = document.querySelector("[data-header]");
  const menuButton = document.querySelector("[data-menu-toggle]");
  const nav = document.querySelector("[data-mobile-nav]");

  const syncHeader = () => header?.classList.toggle("is-scrolled", window.scrollY > 8);
  syncHeader();
  window.addEventListener("scroll", syncHeader, { passive: true });

  const setMenuOpen = (isOpen) => {
    nav?.classList.toggle("is-open", isOpen);
    menuButton?.setAttribute("aria-expanded", String(isOpen));
    menuButton?.setAttribute("aria-label", isOpen ? "بستن منو" : "باز کردن منو");
    if (!isOpen) nav?.querySelectorAll("[data-nav-dropdown]").forEach((dropdown) => { dropdown.open = false; });
  };
  menuButton?.addEventListener("click", () => setMenuOpen(!nav?.classList.contains("is-open")));
  nav?.querySelectorAll("a").forEach((link) => link.addEventListener("click", () => setMenuOpen(false)));
  document.addEventListener("click", (event) => {
    if (nav?.classList.contains("is-open") && !nav.contains(event.target) && !menuButton?.contains(event.target)) setMenuOpen(false);
  });
  window.matchMedia("(min-width: 980px)").addEventListener("change", (event) => {
    if (event.matches) setMenuOpen(false);
  });
  const navDropdowns = nav?.querySelectorAll("[data-nav-dropdown]") ?? [];
  navDropdowns.forEach((dropdown) => dropdown.querySelector("summary")?.addEventListener("click", () => {
    if (!dropdown.open) navDropdowns.forEach((other) => { if (other !== dropdown) other.open = false; });
  }));
  document.addEventListener("click", (event) => {
    navDropdowns.forEach((dropdown) => {
      if (!dropdown.contains(event.target)) dropdown.open = false;
    });
  });
  document.addEventListener("keydown", (event) => {
    if (event.key !== "Escape") return;
    const openDropdown = [...navDropdowns].find((dropdown) => dropdown.open);
    if (openDropdown) {
      openDropdown.open = false;
      openDropdown.querySelector("summary")?.focus();
    } else if (nav?.classList.contains("is-open")) { setMenuOpen(false); menuButton?.focus(); }
  });

  const themeToggle = document.querySelector("[data-theme-toggle]");
  const syncThemeToggle = () => {
    const light = root.dataset.theme === "light";
    themeToggle?.setAttribute("aria-label", light ? "فعال کردن حالت تیره" : "فعال کردن حالت روشن");
    themeToggle?.setAttribute("aria-pressed", String(light));
  };
  themeToggle?.addEventListener("click", () => {
    const isLight = root.dataset.theme === "light";
    root.dataset.theme = isLight ? "dark" : "light";
    try { localStorage.setItem("rts-theme", root.dataset.theme); } catch { /* storage is optional */ }
    syncThemeToggle();
  });

  try {
    const savedTheme = localStorage.getItem("rts-theme");
    if (savedTheme === "dark" || savedTheme === "light") root.dataset.theme = savedTheme;
  } catch { /* storage is optional */ }
  syncThemeToggle();

  const closeDialog = (dialog) => {
    if (dialog?.open) dialog.close();
  };

  document.querySelectorAll("[data-dialog-open]").forEach((trigger) => {
    trigger.addEventListener("click", () => {
      const dialog = document.getElementById(trigger.dataset.dialogOpen);
      if (dialog?.showModal) {
        const requestType = dialog.querySelector("[name='requestType']");
        if (requestType && trigger.dataset.requestType) requestType.value = trigger.dataset.requestType;
        dialog.showModal();
      }
    });
  });

  document.querySelectorAll("[data-dialog-close]").forEach((button) => {
    button.addEventListener("click", () => closeDialog(button.closest("dialog")));
  });

  document.querySelectorAll("dialog").forEach((dialog) => {
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) closeDialog(dialog);
    });
  });

  document.querySelectorAll("[data-demo-form]").forEach((form) => {
    form.addEventListener("submit", (event) => {
      event.preventDefault();
      const status = form.querySelector("[data-form-status]");
      if (!status) return;
      status.hidden = false;
      status.textContent = "در نسخه‌ی اولیه، این فرم نمایشی است و پس از اتصال پنل مدیریت فعال می‌شود.";
      form.querySelector("button[type=submit]")?.setAttribute("disabled", "disabled");
    });
  });

  document.querySelectorAll(".public-request-form, .seminar-registration-form, [data-assessment-form]").forEach((form) => {
    form.addEventListener("submit", (event) => {
      const button = event.submitter;
      if (!button || !form.checkValidity()) return;
      setTimeout(() => {
        if (event.defaultPrevented) return;
        button.disabled = true;
        button.dataset.originalLabel = button.textContent;
        button.textContent = "در حال ثبت…";
      }, 0);
    });
  });
  window.addEventListener("pageshow", () => {
    document.querySelectorAll("[data-original-label]").forEach((button) => {
      button.disabled = false;
      button.textContent = button.dataset.originalLabel;
      delete button.dataset.originalLabel;
    });
  });

  const firstError = document.querySelector(".public-request-form .input-validation-error, .seminar-registration-form .input-validation-error");
  const summaryError = document.querySelector(".public-request-form .validation-summary-errors, .seminar-registration-form .validation-summary-errors");
  if (firstError) firstError.focus();
  else if (summaryError?.textContent.trim()) summaryError.focus();

  const revealObserver = "IntersectionObserver" in window
    ? new IntersectionObserver((entries, observer) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return;
        entry.target.classList.add("is-visible");
        observer.unobserve(entry.target);
      });
    }, { threshold: 0.12 })
    : null;

  document.querySelectorAll(".reveal-up").forEach((element) => {
    if (revealObserver && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
      element.classList.add("reveal-ready");
      revealObserver.observe(element);
    } else element.classList.add("is-visible");
  });
})();
