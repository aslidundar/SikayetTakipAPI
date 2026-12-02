const API_BASE = "/api";

// Token'ı tarayıcıda saklama (sayfa yenilense de kalıcı)
function tokenKaydet(data) {
    localStorage.setItem("token", data.token);
    localStorage.setItem("adSoyad", data.ad + " " + data.soyad);
    localStorage.setItem("rol", data.rol);
    localStorage.setItem("email", data.email);
}

function tokenAl() {
    return localStorage.getItem("token");
}

function girisYapmisMi() {
    return !!tokenAl();
}

function cikisYap() {
    localStorage.clear();
    window.location.href = "index.html";
}

// Her API isteğine otomatik olarak token ekleyen yardımcı fonksiyon
async function apiIstek(endpoint, method = "GET", body = null) {
    const headers = { "Content-Type": "application/json" };
    const token = tokenAl();
    if (token) {
        headers["Authorization"] = "Bearer " + token;
    }

    const options = { method, headers };
    if (body) {
        options.body = JSON.stringify(body);
    }

    const response = await fetch(API_BASE + endpoint, options);

    if (response.status === 401) {
        // Token geçersiz/süresi dolmuş
        cikisYap();
        return null;
    }

    return response;
}

// Login sayfasında sayfa yüklendiğinde zaten giriş yapılmışsa yönlendir
if (window.location.pathname.endsWith("index.html") || window.location.pathname === "/") {
    if (girisYapmisMi()) {
        window.location.href = "sikayetler.html";
    }
}

// Diğer sayfalarda (login hariç) giriş yapılmamışsa login'e yönlendir
function girisKontrolYap() {
    if (!girisYapmisMi()) {
        window.location.href = "index.html";
    }
}