document.addEventListener("DOMContentLoaded", async function () {
    girisKontrolYap();

    const rol = localStorage.getItem("rol");
    if (rol !== "SuperAdmin" && rol !== "Personel") {
        toastGoster("Bu sayfaya erişim yetkiniz yok.", "hata");
        setTimeout(() => window.location.href = "sikayetler.html", 1200);
        return;
    }

    document.getElementById("kullaniciAdSoyad").textContent = localStorage.getItem("adSoyad");
    document.getElementById("kullaniciRol").textContent = rol;

    await istatistikYukle();
});

const durumIsimleri = {
    "Yeni": "Yeni",
    "Inceleniyor": "İnceleniyor",
    "Cozuldu": "Çözüldü",
    "Kapatildi": "Kapatıldı"
};

const durumRenkleri = {
    "Yeni": "#3B82C4",
    "Inceleniyor": "#E3A008",
    "Cozuldu": "#1F9D6C",
    "Kapatildi": "#6B7785"
};

async function istatistikYukle() {
    const response = await apiIstek("/Sikayet/istatistik");
    if (!response || !response.ok) {
        toastGoster("İstatistikler yüklenemedi.", "hata");
        return;
    }

    const data = await response.json();
    statKartlariCiz(data);
    durumGrafigiCiz(data.durumDagilimi);
    departmanGrafigiCiz(data.departmanDagilimi);
    sonSikayetleriCiz(data.sonSikayetler);
}

function statKartlariCiz(data) {
    const grid = document.getElementById("statGrid");
    grid.innerHTML = "";

    const toplamKart = document.createElement("div");
    toplamKart.className = "stat-card";
    toplamKart.innerHTML = `<div class="sayi">${data.toplamSikayet}</div><div class="etiket">Toplam Şikayet</div>`;
    grid.appendChild(toplamKart);

    data.durumDagilimi.forEach(d => {
        const kart = document.createElement("div");
        kart.className = "stat-card";
        kart.innerHTML = `<div class="sayi" style="color:${durumRenkleri[d.durum] || '#0E2A47'}">${d.sayi}</div><div class="etiket">${durumIsimleri[d.durum] || d.durum}</div>`;
        grid.appendChild(kart);
    });
}

function durumGrafigiCiz(durumDagilimi) {
    const ctx = document.getElementById("durumChart");

    new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: durumDagilimi.map(d => durumIsimleri[d.durum] || d.durum),
            datasets: [{
                data: durumDagilimi.map(d => d.sayi),
                backgroundColor: durumDagilimi.map(d => durumRenkleri[d.durum] || '#6B7785')
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'bottom' }
            }
        }
    });
}

function departmanGrafigiCiz(departmanDagilimi) {
    const ctx = document.getElementById("departmanChart");

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: departmanDagilimi.map(d => d.departman || "Belirsiz"),
            datasets: [{
                label: 'Şikayet Sayısı',
                data: departmanDagilimi.map(d => d.sayi),
                backgroundColor: '#D64526'
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: false }
            },
            scales: {
                y: { beginAtZero: true, ticks: { stepSize: 1 } }
            }
        }
    });
}

function sonSikayetleriCiz(sonSikayetler) {
    const container = document.getElementById("sonSikayetlerListe");
    container.innerHTML = "";

    if (sonSikayetler.length === 0) {
        container.innerHTML = `<p style="color:#999; font-size:14px;">Henüz şikayet yok.</p>`;
        return;
    }

    sonSikayetler.forEach(s => {
        const item = document.createElement("div");
        item.className = "son-sikayet-item";
        item.innerHTML = `
            <span class="baslik">${s.baslik}</span>
            <span class="tarih">${new Date(s.olusturmaTarihi).toLocaleDateString("tr-TR")}</span>
        `;
        container.appendChild(item);
    });
}

function geriDon() {
    window.location.href = "sikayetler.html";
}