/* Səbət sətirləri istifadəçinin öz seçimidir; HTML şablonu Views/Cart/Index.cshtml-dədir. */
(function () {
  const { $, fmt, root, cart, orders, auth, whatsapp, toast } = Shop;

  function row(i) {
    const el = $("#rowTemplate").content.firstElementChild.cloneNode(true);
    el.dataset.key = i.key;
    $("[data-link]", el).href = root + (i.type === "game" ? "games/" : "subscriptions/") + encodeURIComponent(i.id);
    const img = $("img", el), brand = $(".brand", el);
    if (i.type === "game") {
      img.src = root + i.image.replace(/^\//, "");
      brand.remove();
    } else {
      brand.style.setProperty("--brand", i.colors[0]);
      brand.style.setProperty("--brand-2", i.colors[1]);
      brand.textContent = i.name[0];
      img.remove();
    }
    $(".info b", el).textContent = i.name;
    $(".info small", el).textContent = i.note + " · " + fmt(i.price);
    $(".qty span", el).textContent = i.qty;
    $('[data-act="dec"]', el).disabled = i.qty <= 1;
    $(".line-total", el).textContent = fmt(i.price * i.qty);
    return el;
  }

  function render() {
    const items = cart.items();
    $("#cartLayout").hidden = !items.length;
    $("#emptyCart").hidden = !!items.length;
    $("#items").replaceChildren(...items.map(row));
    $("#sumCount").textContent = cart.count();
    $("#sumTotal").textContent = fmt(cart.total());
  }

  $("#items").addEventListener("click", (e) => {
    const act = e.target.dataset.act;
    if (!act) return;
    const key = e.target.closest(".cart-row").dataset.key;
    const item = cart.items().find((i) => i.key === key);
    if (act === "rm") cart.remove(key);
    else cart.setQty(key, item.qty + (act === "inc" ? 1 : -1));
  });
  $("#clear").addEventListener("click", () => { if (confirm("Səbət boşaldılsın?")) cart.clear(); });
  $("#checkout").addEventListener("click", () => {
    const order = orders.add(cart.items());
    const user = auth.current();
    const lines = order.items.map((i, n) => `${n + 1}. ${i.name} (${i.note}) × ${i.qty} = ${fmt(i.price * i.qty)}`);
    whatsapp([`Salam! Sifariş ${order.number}`, ...lines, `Cəmi: ${fmt(order.total)}`, user ? `Ad: ${user.name}\nE-poçt: ${user.email}` : ""].join("\n").trim());
    toast("Sifariş mesajı hazırlandı: " + order.number);
  });

  document.addEventListener("cart:change", render);
  window.addEventListener("storage", render);
  render();
})();
