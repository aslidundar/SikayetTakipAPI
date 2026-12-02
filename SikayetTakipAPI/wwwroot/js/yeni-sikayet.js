let harita;
let secilenMarker;
let seciliEnlem = null;
let seciliBoylam = null;

document.addEventListener("DOMContentLoaded", async function () {
    girisKontrolYap();

    document.getElementById("kullaniciAdSoyad").textContent = localStorage.getItem("adSoyad");
    document.getElementById("kullaniciRol").textContent = localStorage.getItem("rol");

    await departmanlariDoldur();
    haritayiBaslat();
});

function haritayiBaslat() {
    harita = L.map('harita').setView([37.0000, 35.3213], 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap katkıda bulunanlar',
        maxZoom: 19
    }).addTo(harita);

    harita.on('click', function (e) {
        konumSec(e.latlng.lat, e.latlng.lng);
    });
}

async function konumSec(lat, lng) {
    seciliEnlem = lat;
    seciliBoylam = lng;

    if (secilenMarker) {
        harita.removeLayer(secilenMarker);
    }

    secilenMarker = L.marker([lat, lng]).addTo(harita);

    document.getElementById("konumBilgi").textContent = "Adres bulunuyor...";

    const adres = await adresBul(lat, lng);

    if (adres) {
        document.getElementById("konumInput").value = adres;
        document.getElementById("konumBilgi").textContent =
            `Koordinat: ${lat.toFixed(6)}, ${lng.toFixed(6)}`;
    } else {
        document.getElementById("konumBilgi").textContent =
            `Koordinat: ${lat.toFixed(6)}, ${lng.toFixed(6)} (adres bulunamadı)`;
    }
}

async function adresBul(lat, lng) {
    try {
        const response = await fetch(
            `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}&zoom=16&accept-language=tr`
        );

        if (!response.ok) return null;

        const data = await response.json();

        if (data && data.address) {
            const a = data.address;
            const parcalar = [
                a.suburb || a.neighbourhood || a.quarter,
                a.town || a.county,
                a.city_district,
                a.city || a.province
            ].filter(Boolean);

            const benzersiz = [...new Set(parcalar)];
            return benzersiz.slice(0, 2).join(", ");
        }

        return data.display_name || null;
    } catch (err) {
        console.error("Adres bulma hatası:", err);
        return null;
    }
}

function konumumuKullan() {
    if (!navigator.geolocation) {
        toastGoster("Tarayıcınız konum özelliğini desteklemiyor.", "hata");
        return;
    }

    document.getElementById("konumBilgi").textContent = "Konum alınıyor...";

    navigator.geolocation.getCurrentPosition(
        function (position) {
            const lat = position.coords.latitude;
            const lng = position.coords.longitude;

            harita.setView([lat, lng], 16);
            konumSec(lat, lng);
        },
        function (error) {
            toastGoster("Konum alınamadı: " + error.message, "hata");
            document.getElementById("konumBilgi").textContent = "Haritaya tıklayarak konum seçebilirsiniz.";
        }
    );
}

async function departmanlariDoldur() {
    const response = await apiIstek("/Departman");
    if (!response || !response.ok) {
        toastGoster("Departmanlar yüklenemedi.", "hata");
        return;
    }

    const departmanlar = await response.json();
    const select = document.getElementById("departmanSelect");

    // Kategoriye göre grupla
    const gruplar = {};
    departmanlar.forEach(d => {
        const kategori = d.kategori || "Diğer";
        if (!gruplar[kategori]) gruplar[kategori] = [];
        gruplar[kategori].push(d);
    });

    Object.keys(gruplar).forEach(kategori => {
        const optgroup = document.createElement("optgroup");
        optgroup.label = kategori;

        gruplar[kategori].forEach(d => {
            const option = document.createElement("option");
            option.value = d.id;
            option.textContent = d.ad;
            optgroup.appendChild(option);
        });

        select.appendChild(optgroup);
    });
}

document.getElementById("yeniSikayetForm").addEventListener("submit", async function (e) {
    e.preventDefault();

    const dto = {
        baslik: document.getElementById("baslikInput").value,
        aciklama: document.getElementById("aciklamaInput").value,
        konum: document.getElementById("konumInput").value,
        enlem: seciliEnlem,
        boylam: seciliBoylam,
        departmanId: parseInt(document.getElementById("departmanSelect").value)
    };

    const response = await apiIstek("/Sikayet", "POST", dto);

    if (!response || !response.ok) {
        const hata = await response.json();
        toastGoster(hata.mesaj || "Şikayet oluşturulamadı.", "hata");
        return;
    }

    toastGoster("Şikayetiniz başarıyla oluşturuldu.", "basari");
    setTimeout(() => window.location.href = "sikayetler.html", 1200);
});

function geriDon() {
    window.location.href = "sikayetler.html";
}