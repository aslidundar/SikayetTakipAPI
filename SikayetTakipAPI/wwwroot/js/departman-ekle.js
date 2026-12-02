document.addEventListener("DOMContentLoaded", function () {
    girisKontrolYap();

    const rol = localStorage.getItem("rol");
    if (rol !== "SuperAdmin") {
        toastGoster("Bu sayfaya erişim yetkiniz yok.", "hata");
        setTimeout(() => window.location.href = "sikayetler.html", 1200);
        return;
    }

    document.getElementById("kullaniciAdSoyad").textContent = localStorage.getItem("adSoyad");
    document.getElementById("kullaniciRol").textContent = rol;

    departmanlariListele();
});

async function departmanlariListele() {
    const response = await apiIstek("/Departman");
    if (!response || !response.ok) return;

    const departmanlar = await response.json();
    const liste = document.getElementById("departmanListesi");
    liste.innerHTML = "";

    // Kategoriye göre grupla
    const gruplar = {};
    departmanlar.forEach(d => {
        const kategori = d.kategori || "Diğer";
        if (!gruplar[kategori]) gruplar[kategori] = [];
        gruplar[kategori].push(d);
    });

    Object.keys(gruplar).forEach(kategori => {
        const baslik = document.createElement("h4");
        baslik.textContent = kategori;
        baslik.style.cssText = "margin-top:16px; margin-bottom:8px; color:#1e3c72; font-size:14px;";
        liste.appendChild(baslik);

        gruplar[kategori].forEach(d => {
            const li = document.createElement("li");
            li.textContent = d.ad;
            liste.appendChild(li);
        });
    });
}

document.getElementById("departmanForm").addEventListener("submit", async function (e) {
    e.preventDefault();

    const ad = document.getElementById("departmanAdInput").value.trim();
    const kategori = document.getElementById("departmanKategoriSelect").value;

    if (!ad || !kategori) {
        toastGoster("Lütfen departman adı ve kategori girin.", "hata");
        return;
    }

    const response = await apiIstek("/Departman", "POST", { ad, kategori });

    if (!response || !response.ok) {
        toastGoster("Departman eklenemedi.", "hata");
        return;
    }

    document.getElementById("departmanAdInput").value = "";
    document.getElementById("departmanKategoriSelect").value = "";
    await departmanlariListele();
    toastGoster("Departman başarıyla eklendi.", "basari");
});

function geriDon() {
    window.location.href = "sikayetler.html";
}