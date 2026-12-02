function toastGoster(mesaj, tip = "basari") {
    // tip: "basari", "hata", "bilgi"

    let container = document.getElementById("toastContainer");
    if (!container) {
        container = document.createElement("div");
        container.id = "toastContainer";
        container.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 9999;
            display: flex;
            flex-direction: column;
            gap: 10px;
        `;
        document.body.appendChild(container);
    }

    const toast = document.createElement("div");

    const renkler = {
        basari: "#27ae60",
        hata: "#e74c3c",
        bilgi: "#3498db"
    };

    const ikonlar = {
        basari: "✓",
        hata: "✕",
        bilgi: "ℹ"
    };

    toast.style.cssText = `
        background: ${renkler[tip] || renkler.basari};
        color: #fff;
        padding: 14px 20px;
        border-radius: 8px;
        box-shadow: 0 4px 15px rgba(0,0,0,0.2);
        font-size: 14px;
        font-weight: 600;
        display: flex;
        align-items: center;
        gap: 10px;
        min-width: 250px;
        max-width: 400px;
        opacity: 0;
        transform: translateX(30px);
        transition: all 0.3s ease;
    `;

    toast.innerHTML = `<span style="font-size:16px;">${ikonlar[tip] || ikonlar.basari}</span><span>${mesaj}</span>`;

    container.appendChild(toast);

    // Animasyonla göster
    setTimeout(() => {
        toast.style.opacity = "1";
        toast.style.transform = "translateX(0)";
    }, 10);

    // 3.5 saniye sonra kaybol
    setTimeout(() => {
        toast.style.opacity = "0";
        toast.style.transform = "translateX(30px)";
        setTimeout(() => toast.remove(), 300);
    }, 3500);
}