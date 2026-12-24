/* Bütün səhifələr üçün ortaq interaktiv hissə. Məhsul məlumatı Razor HTML-indən (data-*) oxunur.
   Səbət, istifadəçi və sifarişlər brauzer yaddaşındadır (yalnız demo, şifrə saxlanılmır). */
window.Shop = (function () {
  const $ = (s, el = document) => el.querySelector(s);
  const $$ = (s, el = document) => [...el.querySelectorAll(s)];
  const root = document.body.dataset.root || "/";
  const fmt = (n) => Number(n).toFixed(2) + " ₼";
  const planLabel = (m) => (m === 12 ? "1 il" : m + " ay");

  const memory = {};
  function read(key, fallback) {
    try {
      const v = localStorage.getItem("ob_" + key);
      return v === null ? (memory[key] ?? fallback) : JSON.parse(v);
    } catch (e) { return memory[key] ?? fallback; }
  }
  function write(key, value) {
    memory[key] = value;
    try { localStorage.setItem("ob_" + key, JSON.stringify(value)); } catch (e) {}
  }
  const changed = () => document.dispatchEvent(new CustomEvent("cart:change"));

  const cart = {
    items: () => read("cart", []),
    count: () => cart.items().reduce((s, i) => s + i.qty, 0),
    total: () => cart.items().reduce((s, i) => s + i.qty * i.price, 0),
    add(item) {
      const items = cart.items();
      const found = items.find((i) => i.key === item.key);
      if (found) found.qty = Math.min(99, found.qty + 1);
      else items.push({ ...item, qty: 1 });
      write("cart", items); changed();
    },
    setQty(key, qty) {
      const items = cart.items();
      const found = items.find((i) => i.key === key);
      if (found) found.qty = Math.min(99, Math.max(1, qty));
      write("cart", items); changed();
    },
    remove(key) { write("cart", cart.items().filter((i) => i.key !== key)); changed(); },
    clear() { write("cart", []); changed(); }
  };

  const auth = {
    current: () => read("session", null),
    register(user) {
      const users = read("users", []);
      if (users.some((u) => u.email === user.email)) return { error: "Bu e-poçt ilə hesab artıq var." };
      users.push(user);
      write("users", users); write("session", user);
      return { user };
    },
    login(email) {
      const user = read("users", []).find((u) => u.email === email);
      if (!user) return { error: "Bu e-poçt ilə hesab tapılmadı. Əvvəlcə qeydiyyatdan keçin." };
      write("session", user);
      return { user };
    },
    update(data) {
      const user = { ...auth.current(), ...data };
      write("users", read("users", []).map((u) => (u.email === user.email ? user : u)));
      write("session", user);
    },
    logout: () => write("session", null)
  };

  const orders = {
    mine() {
      const u = auth.current();
      return u ? read("orders", []).filter((o) => o.email === u.email) : [];
    },
    add(items) {
      const u = auth.current();
      const order = {
        number: "OB-" + Date.now().toString().slice(-6),
        date: new Date().toISOString(),
        email: u ? u.email : "",
        items,
        total: items.reduce((s, i) => s + i.qty * i.price, 0)
      };
      write("orders", [order, ...read("orders", [])]);
      return order;
    }
  };

  function toast(msg) {
    let t = $("#toast");
    if (!t) {
      t = document.createElement("div");
      t.id = "toast"; t.className = "toast"; t.setAttribute("role", "status");
      document.body.appendChild(t);
    }
    t.textContent = msg;
    t.classList.add("show");
    clearTimeout(toast.timer);
    toast.timer = setTimeout(() => t.classList.remove("show"), 2200);
  }

  function whatsapp(text) {
    const num = (document.body.dataset.whatsapp || "").replace(/\D/g, "");
    window.open("https://wa.me/" + num + "?text=" + encodeURIComponent(text), "_blank", "noopener");
  }

  /* Seçilmiş müddət: kartda <select>, detal səhifəsində radio */
  function plan(item) {
    const el = $("select.plan-select", item)?.selectedOptions[0] || $('input[name="plan"]:checked', item);
    return { months: Number(el.value), price: Number(el.dataset.price) };
  }

  document.addEventListener("click", (e) => {
    const gameBtn = e.target.closest("[data-add-game]");
    const subBtn = e.target.closest("[data-add-sub]");
    if (!gameBtn && !subBtn) return;
    const item = (gameBtn || subBtn).closest("[data-item]");
    const d = item.dataset;
    if (gameBtn) {
      const platform = gameBtn.dataset.platform;
      cart.add({ key: d.id + "|" + platform, type: "game", id: d.id, name: d.name, note: platform + " · Rəqəmsal açar", price: Number(d.price), image: d.image });
      toast(d.name + " (" + platform + ") səbətə əlavə olundu");
    } else {
      const p = plan(item);
      cart.add({ key: d.id + "|" + p.months, type: "sub", id: d.id, name: d.name, note: planLabel(p.months) + " abunəlik", price: p.price, colors: d.colors.split(" ") });
      toast(d.name + " səbətə əlavə olundu");
    }
  });
  document.addEventListener("change", (e) => {
    if (!e.target.matches("select.plan-select")) return;
    const item = e.target.closest("[data-item]");
    $("[data-price-label]", item).textContent = fmt(plan(item).price);
  });

  /* Layout: hesab linki, səbət sayı, mobil menyu */
  const user = auth.current();
  const account = $("#accountLink");
  if (user) { account.href = root + "profile"; account.title = user.name; account.setAttribute("aria-label", "Profil"); }

    const updateCount = (bump) => {
        const el = $("#cartCount");
        if (!el) return;

        if (bump) {
            el.classList.remove("bump");
            void el.offsetWidth;
            el.classList.add("bump");
        }
    };

    document.addEventListener("cart:change", () => updateCount(true));

  $("#menuToggle").addEventListener("click", (e) => {
    const open = $("#mainNav").classList.toggle("open");
    e.currentTarget.setAttribute("aria-expanded", String(open));
  });

  return { $, $$, root, fmt, planLabel, cart, auth, orders, toast, whatsapp, plan };
})();
