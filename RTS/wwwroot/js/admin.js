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
})();
