(() => {
  const shell = document.querySelector("[data-admin-shell]");
  const menuButton = document.querySelector("[data-admin-menu-toggle]");
  const closeButton = document.querySelector("[data-sidebar-close]");
  const overlay = document.querySelector("[data-sidebar-overlay]");

  const closeSidebar = () => {
    shell?.classList.remove("sidebar-open");
    menuButton?.setAttribute("aria-expanded", "false");
  };

  menuButton?.addEventListener("click", () => {
    const isOpen = shell?.classList.toggle("sidebar-open") ?? false;
    menuButton.setAttribute("aria-expanded", String(isOpen));
  });
  closeButton?.addEventListener("click", closeSidebar);
  overlay?.addEventListener("click", closeSidebar);
  document.querySelectorAll(".admin-sidebar a").forEach((link) => link.addEventListener("click", closeSidebar));

  document.addEventListener("change", (event) => {
    const select = event.target;
    if (select instanceof HTMLSelectElement && select.matches("[data-submit-on-change]")) {
      select.form?.requestSubmit();
    }
  });

  document.addEventListener("submit", (event) => {
    const form = event.target;
    if (!(form instanceof HTMLFormElement)) return;
    const submitterMessage = event.submitter instanceof HTMLElement
      ? event.submitter.dataset.confirmMessage
      : undefined;
    const message = form.dataset.confirmMessage || submitterMessage;
    if (message && !window.confirm(message)) event.preventDefault();
  });
})();
