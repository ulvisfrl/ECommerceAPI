/* Hazır kartları filtrləyir, sıralayır və səhifələyir; yeni kart yaratmır. */
(function () {
  const { $, $$, fmt } = Shop;
  const PER_PAGE = 12;
  const param = (n) => new URLSearchParams(location.search).get(n) || "";
  const grid = $("#grid");
  const cards = $$("[data-item]", grid);
  const discount = (c) => 1 - c.dataset.price / c.dataset.old;
  const sorters = {
    popular: (a, b) => b.dataset.pop - a.dataset.pop,
    new: (a, b) => b.dataset.released.localeCompare(a.dataset.released),
    "price-asc": (a, b) => a.dataset.price - b.dataset.price,
    "price-desc": (a, b) => b.dataset.price - a.dataset.price,
    discount: (a, b) => discount(b) - discount(a),
    name: (a, b) => a.dataset.name.localeCompare(b.dataset.name)
  };

  // Filtr vəziyyəti URL-dən oxunur (paylaşıla bilən linklər)
  let platform = ["PS4", "PS5", "PC", "Xbox"].includes(param("platform")) ? param("platform") : "";
  let page = Math.max(1, parseInt(param("page"), 10) || 1);
  $("#q").value = param("q");
  $("#genre").value = param("genre");
  $("#sort").value = sorters[param("sort")] ? param("sort") : "popular";
  $("#sale").checked = param("sale") === "1";
  $("#stock").checked = param("stock") === "1";
  $("#max").value = param("max") || 130;

  function render() {
    const q = $("#q").value.trim().toLowerCase();
    const max = Number($("#max").value);
    $("#maxOut").textContent = fmt(max);

    const list = cards.filter(({ dataset: d }) =>
      d.name.toLowerCase().includes(q) &&
      (!platform || d.platforms.split(" ").includes(platform)) &&
      (!$("#genre").value || d.genre === $("#genre").value) &&
      Number(d.price) <= max &&
      (!$("#sale").checked || Number(d.old) > Number(d.price)) &&
      (!$("#stock").checked || d.stock === "true")
    ).sort(sorters[$("#sort").value]);

    const total = Math.max(1, Math.ceil(list.length / PER_PAGE));
    page = Math.min(page, total);
    const visible = list.slice((page - 1) * PER_PAGE, page * PER_PAGE);
    cards.forEach((c) => {
      c.hidden = !visible.includes(c);
      const all = c.dataset.platforms.split(" ");
      $("[data-add-game]", c).dataset.platform = all.includes(platform) ? platform : all[0];
    });
    visible.forEach((c) => grid.appendChild(c));

    $("#empty").hidden = list.length > 0;
    $("#count").textContent = list.length + " oyun tapıldı";
    $$("[data-platform-filter]").forEach((b) => {
      b.classList.toggle("active", b.dataset.platformFilter === platform);
      b.setAttribute("aria-pressed", b.dataset.platformFilter === platform);
    });

    const btn = (label, target, disabled, active) =>
      `<button data-goto="${target}" ${disabled ? "disabled" : ""} ${active ? 'class="active" aria-current="page"' : ""}>${label}</button>`;
    $("#pages").innerHTML = total < 2 ? "" :
      btn("‹ Əvvəlki", page - 1, page === 1) +
      Array.from({ length: total }, (_, i) => btn(i + 1, i + 1, false, i + 1 === page)).join("") +
      btn("Növbəti ›", page + 1, page === total);

    const sub = q.length > 1 && $$("#subLinks a").find((a) => a.textContent.toLowerCase().includes(q));
    $("#subHint").hidden = !sub;
    if (sub) {
      const link = $("#subHint a");
      link.href = sub.href;
      link.textContent = sub.textContent + " səhifəsinə keçin →";
    }

    const p = new URLSearchParams();
    if (q) p.set("q", q);
    if (platform) p.set("platform", platform);
    if ($("#genre").value) p.set("genre", $("#genre").value);
    if ($("#sort").value !== "popular") p.set("sort", $("#sort").value);
    if ($("#sale").checked) p.set("sale", "1");
    if ($("#stock").checked) p.set("stock", "1");
    if (max < 130) p.set("max", max);
    if (page > 1) p.set("page", page);
    try { history.replaceState(null, "", location.pathname + (p.toString() ? "?" + p : "")); } catch (e) {}
  }

  const reset = () => { page = 1; render(); };
  ["q", "max"].forEach((id) => $("#" + id).addEventListener("input", reset));
  ["genre", "sort", "sale", "stock"].forEach((id) => $("#" + id).addEventListener("change", reset));
  $("#platforms").addEventListener("click", (e) => {
    const b = e.target.closest("[data-platform-filter]");
    if (b) { platform = b.dataset.platformFilter; reset(); }
  });
  $("#pages").addEventListener("click", (e) => {
    const b = e.target.closest("[data-goto]");
    if (!b) return;
    page = Number(b.dataset.goto);
    render();
    $(".results").scrollIntoView();
  });
  $("#reset").addEventListener("click", () => {
    platform = ""; $("#q").value = ""; $("#genre").value = ""; $("#sort").value = "popular";
    $("#sale").checked = $("#stock").checked = false; $("#max").value = 130;
    reset();
  });
  render();
})();
