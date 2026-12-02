document.getElementById("registerForm").addEventListener("submit", async function (e) {
    e.preventDefault();

    const errorBox = document.getElementById("errorMessage");
    errorBox.classList.remove("show");

    const dto = {
        ad: document.getElementById("adInput").value,
        soyad: document.getElementById("soyadInput").value,
        email: document.getElementById("emailInput").value,
        sifre: document.getElementById("sifreInput").value,
        rol: "Vatandas" // Panelden kayıt olan herkes otomatik olarak Vatandaş rolüyle kaydolur
    };

    try {
        const response = await fetch("/api/Auth/register", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dto)
        });

        if (!response.ok) {
            const hata = await response.json();
            errorBox.textContent = hata.mesaj || "Kayıt başarısız.";
            errorBox.classList.add("show");
            return;
        }

        const data = await response.json();
        tokenKaydet(data);
        window.location.href = "sikayetler.html";

    } catch (err) {
        errorBox.textContent = "Sunucuya bağlanılamadı.";
        errorBox.classList.add("show");
    }
});