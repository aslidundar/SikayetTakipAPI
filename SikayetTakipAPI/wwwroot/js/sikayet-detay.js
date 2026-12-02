let sikayetId = null;
let mevcutSikayet = null;
let kullaniciRol = localStorage.getItem("rol");
let detayHaritaObj = null;

document.addEventListener("DOMContentLoaded", async function () {
    girisKontrolYap();

    const urlParams = new URLSearchParams(window.location.search);
    sikayetId = urlParams.get("id");

    if (!sikayetId) {
        toastGoster("Şikayet ID bulunamadı.", "hata");
        window.location.href = "sikayetler.html";
        return;
    }

    document.getElementById("kullaniciAdSoyad").textContent = localStorage.getItem("adSoyad");
    document.getElementById("kullaniciRol").textContent = kullaniciRol;

    if (kullaniciRol === "SuperAdmin" || kullaniciRol === "Personel") {
        document.getElementById("yonetimPaneli").style.display = "block";
    }
    if (kullaniciRol === "SuperAdmin") {
        document.getElementById("atamaPaneli").style.display = "block";
        await personelListesiDoldur();
    }

    await detayYukle();
});

async function personelListesiDoldur() {
    const response = await apiIstek("/Auth/personel-listesi");
    if (!response || !response.ok) return;

    const personeller = await response.json();
    const select = document.getElementById("personelSelect");
    select.innerHTML = `<option value="">Personel seçin</option>`;

    personeller.forEach(p => {
        const option = document.createElement("option");
        option.value = p.id;
        option.textContent = `${p.adSoyad} (${p.email})`;
        select.appendChild(option);
    });
}

async function detayYukle() {
    const response = await apiIstek(`/Sikayet/${sikayetId}`);
    if (!response || !response.ok) {
        toastGoster("Şikayet bulunamadı.", "hata");
        window.location.href = "sikayetler.html";
        return;
    }

    mevcutSikayet = await response.json();
    ekraniDoldur(mevcutSikayet);
}

function ekraniDoldur(s) {
    document.getElementById("detayBaslik").textContent = s.baslik;
    document.getElementById("detayAciklama").textContent = s.aciklama;
    document.getElementById("detayKonum").textContent = s.konum || "-";
    document.getElementById("detayDepartman").textContent = s.departmanAdi || "-";
    document.getElementById("detayOlusturan").textContent = s.olusturanAdSoyad || "-";
    document.getElementById("detayPersonel").textContent = s.atananPersonelAdSoyad || "Henüz atanmadı";
    document.getElementById("detayTarih").textContent = new Date(s.olusturmaTarihi).toLocaleString("tr-TR");

    const durumBadge = document.getElementById("detayDurum");
    durumBadge.textContent = s.durum;
    durumBadge.className = "durum-badge durum-" + s.durum;

    const durumSelect = document.getElementById("yeniDurumSelect");
    if (durumSelect) durumSelect.value = s.durum;

    // Destek butonu güncelle
    const destekBtn = document.getElementById("destekBtn");
    const destekSayisiText = document.getElementById("destekSayisiText");
    if (s.kullaniciDestekledi) {
        destekBtn.innerHTML = "❤️ Desteklendi";
        destekBtn.style.background = "#c0392b";
    } else {
        destekBtn.innerHTML = "🤍 Destekle";
        destekBtn.style.background = "#e74c3c";
    }
    destekSayisiText.textContent = `${s.destekSayisi || 0} kişi destekliyor`;

    if (s.enlem && s.boylam) {
        document.getElementById("haritaPaneli").style.display = "block";
        haritayiGoster(s.enlem, s.boylam);
    }
}

async function destekleTikla() {
    if (mevcutSikayet.kullaniciDestekledi) {
        const response = await apiIstek(`/Sikayet/${sikayetId}/destekle`, "DELETE");
        if (!response || !response.ok) {
            toastGoster("Bir hata oluştu.", "hata");
            return;
        }
        toastGoster("Desteğiniz kaldırıldı.", "bilgi");
    } else {
        const response = await apiIstek(`/Sikayet/${sikayetId}/destekle`, "POST");
        if (!response || !response.ok) {
            toastGoster("Bir hata oluştu.", "hata");
            return;
        }
        toastGoster("Şikayeti desteklediniz!", "basari");
    }

    await detayYukle();
}

function haritayiGoster(lat, lng) {
    if (detayHaritaObj) {
        detayHaritaObj.setView([lat, lng], 16);
        L.marker([lat, lng]).addTo(detayHaritaObj);
        return;
    }

    detayHaritaObj = L.map('detayHarita').setView([lat, lng], 16);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap katkıda bulunanlar',
        maxZoom: 19
    }).addTo(detayHaritaObj);

    L.marker([lat, lng]).addTo(detayHaritaObj);
}

async function durumGuncelle() {
    const yeniDurum = document.getElementById("yeniDurumSelect").value;

    const response = await apiIstek(`/Sikayet/${sikayetId}/durum`, "PUT", { yeniDurum });

    if (!response || !response.ok) {
        const hata = await response.json();
        toastGoster(hata.mesaj || "Durum güncellenemedi.", "hata");
        return;
    }

    toastGoster("Durum başarıyla güncellendi.", "basari");
    await detayYukle();
}

async function personelAta() {
    const personelId = document.getElementById("personelSelect").value;

    if (!personelId) {
        toastGoster("Lütfen bir personel seçin.", "hata");
        return;
    }

    const response = await apiIstek(`/Sikayet/${sikayetId}/ata`, "PUT", { personelId: parseInt(personelId) });

    if (!response || !response.ok) {
        const hata = await response.json();
        toastGoster(hata.mesaj || "Atama yapılamadı.", "hata");
        return;
    }

    toastGoster("Personel başarıyla atandı.", "basari");
    await detayYukle();
}

function geriDon() {
    window.location.href = "sikayetler.html";
}