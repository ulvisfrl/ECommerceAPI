/* Abunəliklər: kateqoriya filtri (siyahı) və müddət seçimi / WhatsApp sifarişi (detal) */
(function () {
  const { $, $$, fmt, planLabel, plan, orders, whatsapp } = Shop;

  const categories = $("#categories");
  if (categories) categories.addEventListener("click", (e) => {
    const b = e.target.closest("[data-cat]");
    if (!b) return;
    const cards = $$("#grid [data-item]");
    cards.forEach((c) => (c.hidden = !!b.dataset.cat && c.dataset.category !== b.dataset.cat));
    $("#count").textContent = cards.filter((c) => !c.hidden).length + " xidmət";
    $$("[data-cat]", categories).forEach((x) => {
      x.classList.toggle("active", x === b);
      x.setAttribute("aria-pressed", x === b);
    });
  });

  const plans = $(".plans");
  if (!plans) return;
  const item = plans.closest("[data-item]");
  const show = () => ($("#price").textContent = fmt(plan(item).price));
  plans.addEventListener("change", show);
  show();
  $("#order").addEventListener("click", () => {
    const p = plan(item);
    const name = item.dataset.name;
    const order = orders.add([{ name, note: planLabel(p.months) + " abunəlik", price: p.price, qty: 1 }]);
    whatsapp(`Salam! Sifariş ${order.number}\n${name} — ${planLabel(p.months)}\nQiymət: ${fmt(p.price)}`);
  });
})();
