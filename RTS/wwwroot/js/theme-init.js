(() => {
  try {
    const theme = localStorage.getItem("rts-theme");
    if (theme === "light" || theme === "dark") document.documentElement.dataset.theme = theme;
  } catch { /* Storage is optional. */ }
})();
