<div align="center">

# Pulse Messenger & Dark NOC — İstemci-Sunucu Chat (`YMH219-ChatApp`)

**Asenkron TCP/IP soket mimarisi üzerinde kenar çubuklu modern istemci ve koyu NOC sunucu yönetim konsolu.**

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![Network](https://img.shields.io/badge/Protokol-TCP%2FIP%20async%2Fawait-4F46E5?style=flat-square)](#)
[![Architecture](https://img.shields.io/badge/Çözüm-ChatCommon%20%2B%20Server%20%2B%20Client-38BDF8?style=flat-square)](#tasarım-sistemi-ve-uiux-mimarisi)
[![E2E](https://img.shields.io/badge/E2E%20TCP%20Testi-Geçti-10B981?style=flat-square)](#bilinen-sınırlamalar--geliştirme-notları)

</div>

---

## Proje Adı ve Kısa Açıklama

**YMH219-ChatApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında geliştirilmiş, `ChatCommon` ortak JSON mesajlaşma protokolünü paylaşan çok katmanlı bir **İstemci (`Pulse Messenger`) — Sunucu (`Pulse NOC`)** masaüstü sohbet sistemidir.

> [!NOTE]
> **İki Farklı Rol, İki Özgün Tasarım:** Sunucu yönetici zihniyeti için yüksek kontrastlı **Koyu NOC Konsolu (`ServerForm`)**, kullanıcı mesajlaşması için ise Derin İndigo kenar çubuklu ferah **Pulse Messenger (`ClientForm`)** tasarlandı.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Katman | Teknoloji / Bileşen | Rolü |
| :--- | :--- | :--- |
| **Hedef Çatı** | `.NET 8.0 (LTS)` (`net8.0` + `net8.0-windows`) | Çapraz makine ve Visual Studio 2022+ tam uyumluluğu |
| **Ağ İletişimi** | `TcpListener`, `TcpClient`, `NetworkStream`, `StreamReader/Writer` | Tam asenkron (`async/await`) çoklu istemci soket yönetimi |
| **Arayüz** | `MessengerControls` + `ChatBubblePanel` (`ChatClient`), `NocControls` (`ChatServer`) | Yatay üst barsız özel GDI+ bileşenler |
| **Harici NuGet Paketi** | Yok | Saf .NET 8 ağ ve serileştirme API'leri |

---

## Kurulum ve Çalıştırma Adımları

### 1. Visual Studio 2022+ ile Çalıştırma
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-ChatApp.git
```
1. `YMH219-ChatApp.sln` dosyasını Visual Studio'da açın.
2. Önce `ChatServer` projesini başlatın, ardından bir veya daha fazla `ChatClient` örneği çalıştırın.

### 2. .NET CLI ile Çalıştırma
```bash
# Terminal 1 — Sunucu (isteğe bağlı: -- --port 5000 --start)
dotnet run --project ChatServer/ChatServer.csproj

# Terminal 2 — İstemci 1
dotnet run --project ChatClient/ChatClient.csproj -- --user Utku

# Terminal 3 — İstemci 2
dotnet run --project ChatClient/ChatClient.csproj -- --user Zeynep
```

---

## Uygulamanın Temel Özellikleri

- **Çoklu İstemci Sunucu (`TcpChatServer`):** Dinleme portu ayarlama, `Başlat`/`Durdur`, sol NOC rayında `Dinlenen Port`, `Aktif İstemci`, `Kayıtlı Olay` sayacı, canlı istemci IP/saat listesi ve tüm bağlı istemcilere **Sistem Duyurusu Gönderme**.
- **Kenar Çubuklu Sohbet İstemcisi (`TcpChatClient`):** Sol İndigo raydan tek tıkla bağlantı, `# Herkes (Genel Oda)` veya seçili kullanıcıya **Özel Mesaj (DM)** gönderimi, zaman damgalı balonlar ve `.txt` sohbet kaydı dışa aktarımı.
- **Sağlam Hata Yönetimi:** Ulaşılamayan sunucu veya ani bağlantı kopmalarında uygulama çökmeden `Sistem` rozeti veya uyarı iletişim kutusuyla kullanıcıyı bilgilendirir.

---

## Tasarım Sistemi ve UI/UX Mimarisi

| Uygulama | Tasarım Yaklaşımı & Renk Token'ları |
| :--- | :--- |
| **`ChatClient` (Pulse Messenger)** | Sol `295px` Derin İndigo Ray (`#161B2E`) + Sağ `#F1F5F9` Konuşma Sahnesi · Kendi balonları `#4F46E5`, karşı taraf `#FFFFFF`, özel DM `#F3E8FF` |
| **`ChatServer` (Pulse NOC Server)** | Sol `300px` Koyu Slate Ray (`#0F172A`) + Sağ `#090D16` Paket & Duyuru Terminali · Camgöbeği (`#38BDF8`) ve Zümrüt (`#10B981`) vurgular |
| **Geometri Kuralı** | İki uygulamada da yatay üst bar yoktur; bağlantı ve yönetim kontrolleri sol sabit rayda gruplanmıştır |

---

## Son Güncelleme — Neler Değişti (v3.0)?

- **Üst Barlar Kaldırılarak İki Ayrı Arayüz Oluşturuldu:** İstemci tarafı `MessengerControls.cs` (Deep Indigo Sidebar), sunucu tarafı `NocControls.cs` (Dark NOC Rail) ile sıfırdan yenilendi.
- **Canlı TCP Döngü Testi (E2E):** Gerçek `TcpListener` + 2 eşzamanlı `TcpChatClient` (`Utku` ve `Zeynep`) üzerinden genel yayın, özel DM, sunucu duyurusu ve kapalı port hata yakalama test edildi.

---

## Ekran Görüntüleri

### 1. Pulse NOC Sunucu Konsolu (`2` Bağlı İstemci, Canlı Paketler ve Duyuru)
![ChatServer Ekranı](docs/screenshot-1.png)

### 2. Pulse Messenger İstemcisi (`Utku` & `Zeynep` Balonları ve Sistem Duyurusu)
![ChatClient Ekranı](docs/screenshot-2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- **Neden `.NET 8.0 (LTS)` Seçildi?** Farklı bilgisayarlarda ve Visual Studio 2022+ kurulumlarında uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil güncel SDK'larla sorunsuz derlenir.
- Varsayılan adres yerel ağ testi için `127.0.0.1:5000` olarak ayarlıdır; ağ üzerindeki farklı makineler için IP alanı değiştirilebilir.

---

## Öğrenci Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
