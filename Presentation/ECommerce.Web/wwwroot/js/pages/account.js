/* Giriş, qeydiyyat və profil (demo) */
(function () {
  const { $, fmt, root, auth, orders, toast } = Shop;
  const emailOk = (v) => /^\S+@\S+\.\S+$/.test(v);
  const val = (id) => $("#" + id).value.trim();
  const fail = (msg) => { $("#error").textContent = msg; };
  const done = (result) => (result.error ? fail(result.error) : (location.href = root + "profile"));

  $("#loginForm")?.addEventListener("submit", (e) => {
    e.preventDefault();
    const email = val("email").toLowerCase();
    if (!emailOk(email)) return fail("E-poçt ünvanını düzgün yazın.");
    if ($("#password").value.length < 8) return fail("Şifrə ən azı 8 simvol olmalıdır.");
    done(auth.login(email));
  });

  $("#registerForm")?.addEventListener("submit", (e) => {
    e.preventDefault();
    const user = { name: val("name"), email: val("email").toLowerCase(), phone: val("phone") };
    if (user.name.length < 2) return fail("Adınızı yazın.");
    if (!emailOk(user.email)) return fail("E-poçt ünvanını düzgün yazın.");
    if (user.phone.replace(/\D/g, "").length < 9) return fail("Telefon nömrəsini düzgün yazın.");
    if ($("#password").value.length < 8) return fail("Şifrə ən azı 8 simvol olmalıdır.");
    if ($("#password").value !== $("#password2").value) return fail("Şifrələr üst-üstə düşmür.");
    done(auth.register(user));
  });

  if (!$("#profile")) return;
  if (!auth.current()) { $("#guest").hidden = false; return; }
  $("#profile").hidden = false;

  const show = () => {
    const u = auth.current();
    $("#avatar").textContent = u.name.charAt(0).toUpperCase();
    $("#userName").textContent = u.name;
    $("#userEmail").textContent = u.email;
    $("#name").value = u.name;
    $("#phone").value = u.phone;
  };
  show();

  const list = orders.mine();
  $("#noOrders").hidden = list.length > 0;
  list.forEach((o) => {
    const el = $("#orderTemplate").content.firstElementChild.cloneNode(true);
    $("[data-number]", el).textContent = o.number;
    $("[data-date]", el).textContent = new Date(o.date).toLocaleDateString("en-GB").replace(/\//g, ".");
    $("[data-total]", el).textContent = fmt(o.total);
    o.items.forEach((i) => {
      const li = document.createElement("li");
      li.append(document.createElement("span"), document.createElement("span"));
      li.firstChild.textContent = `${i.name} · ${i.note} × ${i.qty}`;
      li.lastChild.textContent = fmt(i.price * i.qty);
      $("ul", el).append(li);
    });
    $("#orders").append(el);
  });

  $("#profileForm").addEventListener("submit", (e) => {
    e.preventDefault();
    const name = val("name");
    if (name.length < 2) return toast("Adınızı yazın");
    auth.update({ name, phone: val("phone") });
    show();
    toast("Məlumatlar yadda saxlanıldı");
  });
  $("#logout").addEventListener("click", () => { auth.logout(); location.href = root; });
})();
