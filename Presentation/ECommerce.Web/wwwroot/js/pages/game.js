/* Oyun detalı: platforma seçimi */
(function () {
  const { $, $$ } = Shop;
  $("#platformPick").addEventListener("click", (e) => {
    const b = e.target.closest("[data-p]");
    if (!b) return;
    $("#add").dataset.platform = b.dataset.p;
    $$("#platformPick .chip").forEach((c) => {
      c.classList.toggle("active", c === b);
      c.setAttribute("aria-pressed", c === b);
    });
  });
})();
