let tumSikayetler = [];
let filtrelenmisSikayetler = [];
let kullaniciRol = localStorage.getItem("rol");

let mevcutSayfa = 1;
const sayfaBasinaKayit = 6;

const durumIsimleri = {
    "Yeni": "Yeni",
    "Inceleniyor": "İnceleniyor",
    "Cozuldu": "Çözüldü",
    "Kapatildi": "Kapatıldı"
};

const durumRenkleri = {
    "Yeni": "var(--durum-yeni)",
    "Inceleniyor": "var(--durum-inceleniyor)",
    "Cozuldu": "var(--durum-cozuldu)",
    "Kapatildi": "var(--durum-kapatildi)"
};

// Departman adına göre kategori ikonu ve rengi
function kategoriBilgisi(departmanAdi) {
    const ad = (departmanAdi || "").toLowerCase();

    if (ad.includes("temizlik")) return { ikon: "🧹", renk: "#2E9E6B" };
    if (ad.includes("su") || ad.includes("kanalizasyon")) return { ikon: "💧", renk: "#3B82C4" };
    if (ad.includes("yol") || ad.includes("altyapı")) return { ikon: "🛣️", renk: "#6B7785" };
    if (ad.includes("park") || ad.includes("bahçe")) return { ikon: "🌳", renk: "#2E9E6B" };
    if (ad.includes("zabıta")) return { ikon: "🛡️", renk: "#B33A1F" };
    if (ad.includes("aydınlatma")) return { ikon: "💡", renk: "#E3A008" };
    if (ad.includes("veteriner")) return { ikon: "🐾", renk: "#8E6C4A" };
    if (ad.includes("ulaşım") || ad.includes("trafik")) return { ikon: "🚦", renk: "#3B82C4" };
    if (ad.includes("imar") || ad.includes("şehircilik")) return { ikon: "🏗️", renk: "#6B7785" };
    if (ad.includes("çevre")) return { ikon: "🌿", renk: "#2E9E6B" };
    if (ad.includes("sosyal")) return { ikon: "🤝", renk: "#D64526" };
    if (ad.includes("sağlık")) return { ikon: "🏥", renk: "#B33A1F" };
    if (ad.includes("kültür")) return { ikon: "🎭", renk: "#8E44AD" };
    if (ad.includes("mali") || ad.includes("emlak")) return { ikon: "💰", renk: "#E3A008" };
    if (ad.includes("halkla") || ad.includes("beyaz masa")) return { ikon: "📋", renk: "#0E2A47" };

    return { ikon: "📌", renk: "#0E2A47" };
}

document.addEventListener("DOMContentLoaded", async function () {
    girisKontrolYap();

    document.getElementById("kullaniciAdSoyad").textContent = localStorage.getItem("adSoyad");
    document.getElementById("kullaniciRol").textContent = kullaniciRol;

    if (kullaniciRol === "Vatandas") {
        document.getElementById("yeniSikayetBtn").style.display = "inline-block";
    }

    if (kullaniciRol === "SuperAdmin") {
        document.getElementById("departmanYonetimBtn").style.display = "inline-block";
    }

    if (kullaniciRol === "SuperAdmin" || kullaniciRol === "Personel") {
        document.getElementById("dashboardBtn").style.display = "inline-block";
    }

    await sikayetleriYukle();
    await departmanlariYukle();
});

async function sikayetleriYukle(durumFiltre = "") {
    let endpoint = "/Sikayet";

    if (kullaniciRol === "Vatandas") {
        const userId = await kendiUserIdAl();
        endpoint = `/Sikayet/kullanici/${userId}`;
    } else if (durumFiltre) {
        endpoint = `/Sikayet/durum/${durumFiltre}`;
    }

    const response = await apiIstek(endpoint);
    if (!response || !response.ok) {
        toastGoster("Şikayetler yüklenemedi.", "hata");
        return;
    }

    tumSikayetler = await response.json();
    filtrelenmisSikayetler = tumSikayetler;
    mevcutSayfa = 1;
    gridiDoldur();
}

async function kendiUserIdAl() {
    const token = tokenAl();
    const payload = JSON.parse(atob(token.split(".")[1]));
    return payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || payload["nameid"] || payload["sub"];
}

function aramaYap() {
    const arananMetin = document.getElementById("aramaInput").value.toLowerCase().trim();

    if (!arananMetin) {
        filtrelenmisSikayetler = tumSikayetler;
    } else {
        filtrelenmisSikayetler = tumSikayetler.filter(s =>
            s.baslik.toLowerCase().includes(arananMetin)
        );
    }

    mevcutSayfa = 1;
    gridiDoldur();
}

function gridiDoldur() {
    const grid = document.getElementById("sikayetGrid");
    grid.innerHTML = "";

    if (filtrelenmisSikayetler.length === 0) {
        grid.innerHTML = `<div class="empty-row" style="grid-column:1/-1;">Kayıtlı şikayet bulunamadı.</div>`;
        document.getElementById("sayfalamaContainer").innerHTML = "";
        return;
    }

    const baslangic = (mevcutSayfa - 1) * sayfaBasinaKayit;
    const bitis = baslangic + sayfaBasinaKayit;
    const sayfadakiKayitlar = filtrelenmisSikayetler.slice(baslangic, bitis);

    sayfadakiKayitlar.forEach(s => {
        const kategori = kategoriBilgisi(s.departmanAdi);
        const durumRengi = durumRenkleri[s.durum] || "var(--durum-yeni)";

        const kart = document.createElement("div");
        kart.className = "sikayet-card";
        kart.style.cursor = "pointer";
        kart.onclick = () => detayGoster(s.id);
        kart.innerHTML = `
            <div class="sikayet-card-serit" style="background:${durumRengi}"></div>
            <div class="sikayet-card-icerik">
                <div class="sikayet-card-ust">
                    <span class="kategori-badge" style="color:${kategori.renk}">${kategori.ikon} ${s.departmanAdi || "Belirsiz"}</span>
                    <span class="durum-badge durum-${s.durum}">${durumIsimleri[s.durum] || s.durum}</span>
                </div>
                <div class="sikayet-card-baslik">${s.baslik}</div>
                <div class="sikayet-card-alt">
                    <span>${new Date(s.olusturmaTarihi).toLocaleDateString("tr-TR")}</span>
                    <span class="destek-badge">❤️ ${s.destekSayisi || 0}</span>
                </div>
            </div>
        `;
        grid.appendChild(kart);
    });

    sayfalamayiCiz();
}

function sayfalamayiCiz() {
    const toplamSayfa = Math.ceil(filtrelenmisSikayetler.length / sayfaBasinaKayit);
    const container = document.getElementById("sayfalamaContainer");
    container.innerHTML = "";

    if (toplamSayfa <= 1) return;

    const oncekiBtn = document.createElement("button");
    oncekiBtn.textContent = "← Önceki";
    oncekiBtn.className = "btn-detay";
    oncekiBtn.disabled = mevcutSayfa === 1;
    oncekiBtn.style.opacity = mevcutSayfa === 1 ? "0.4" : "1";
    oncekiBtn.onclick = () => { mevcutSayfa--; gridiDoldur(); };
    container.appendChild(oncekiBtn);

    for (let i = 1; i <= toplamSayfa; i++) {
        const sayfaBtn = document.createElement("button");
        sayfaBtn.textContent = i;
        sayfaBtn.className = "btn-detay";
        if (i === mevcutSayfa) {
            sayfaBtn.style.background = "var(--lacivert)";
            sayfaBtn.style.color = "#fff";
        }
        sayfaBtn.onclick = () => { mevcutSayfa = i; gridiDoldur(); };
        container.appendChild(sayfaBtn);
    }

    const sonrakiBtn = document.createElement("button");
    sonrakiBtn.textContent = "Sonraki →";
    sonrakiBtn.className = "btn-detay";
    sonrakiBtn.disabled = mevcutSayfa === toplamSayfa;
    sonrakiBtn.style.opacity = mevcutSayfa === toplamSayfa ? "0.4" : "1";
    sonrakiBtn.onclick = () => { mevcutSayfa++; gridiDoldur(); };
    container.appendChild(sonrakiBtn);
}

function filtrele() {
    const secilenDurum = document.getElementById("durumFiltre").value;
    document.getElementById("aramaInput").value = "";
    sikayetleriYukle(secilenDurum);
}

function detayGoster(id) {
    window.location.href = `sikayet-detay.html?id=${id}`;
}

function yeniSikayetSayfasinaGit() {
    window.location.href = "yeni-sikayet.html";
}

async function departmanlariYukle() {
    const response = await apiIstek("/Departman");
    if (!response || !response.ok) return;

    const departmanlar = await response.json();
    window.departmanListesi = departmanlar;
}