(function () {
  const { $, whatsapp } = Shop;
  $("#contactForm").addEventListener("submit", (e) => {
    e.preventDefault();
    const name = $("#name").value.trim();
    const message = $("#message").value.trim();
    const error = name.length < 2 ? "Adınızı yazın." : message.length < 5 ? "Mesajınızı yazın." : "";
    $("#error").textContent = error;
    if (!error) whatsapp(`Salam! Mən ${name}.\nMövzu: ${$("#subject").value}\n${message}`);
  });
})();
