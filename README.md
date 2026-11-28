# YMH 219 — Pulse Messenger & Dark NOC Server (İstemci-Sunucu Chat)

## Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, `.NET 8` ve `System.Net.Sockets` (`TcpListener` / `TcpClient`) kullanılarak geliştirilmiş çok katmanlı istemci-sunucu sohbet sistemidir. **v3.0** güncellemesiyle yatay üst barlar kaldırılmış; istemci tarafı kenar çubuklu modern mesajlaşma (**Pulse Messenger**) mimarisine, sunucu tarafı ise koyu **NOC TCP Yönetim Konsolu** mimarisine geçirilmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0` ortak protokol + `net8.0-windows` WinForms uygulamaları)
- **Ağ İletişimi:** `TcpListener`, `TcpClient`, `NetworkStream`, `StreamReader`, `StreamWriter`, `async/await`
- **Arayüz:** `MessengerControls` + `ChatBubblePanel` (`ChatClient`) ve `NocControls` (`ChatServer`)
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.sln` çözüm dosyasını Visual Studio 2022+ ile açın; önce `ChatServer`, ardından bir veya daha fazla `ChatClient` projesini başlatın.

### .NET CLI ile Çalıştırma
```bash
# Terminal 1 — Sunucu (isteğe bağlı --port 5000 --start)
dotnet run --project ChatServer/ChatServer.csproj

# Terminal 2 — İstemci 1
dotnet run --project ChatClient/ChatClient.csproj -- --user Utku

# Terminal 3 — İstemci 2
dotnet run --project ChatClient/ChatClient.csproj -- --user Zeynep
```

## Uygulamanın Temel Özellikleri
- **Sunucu (`ChatServer` — Pulse NOC):** Port ayarı, `Başlat`/`Durdur`, sol koyu rayda `Dinlenen Port`, `Aktif İstemci`, `Kayıtlı Olay` KPI kutuları, bağlı istemci kartları, alt **Duyuru Gönder** çubuğu ve `.txt` log dışa aktarma.
- **İstemci (`ChatClient` — Pulse Messenger):** Sol Derin İndigo (`#161B2E`) kenar çubuğunda sunucu/port/kullanıcı bağlantısı, çevrimiçi oda/kişi seçimi (`# Herkes` veya özel DM) ve `.txt` sohbet kaydı; sağda tam yükseklikli `ChatBubblePanel` sohbet alanı.
- **Hata Yönetimi:** Sunucu erişilemediğinde veya bağlantı koptuğunda kullanıcı anlaşılır biçimde bilgilendirilir.

## Tasarım Mimarisi ve Metrikleri
- **İstemci (`Pulse Messenger`):** Sol `295px` Derin İndigo (`#161B2E`) kenar çubuğu + sağda ferah `#F1F5F9` konuşma sahnesi; kendi mesajlarımız sağda İndigo (`#4F46E5`), karşı mesajlar solda avatarlı beyaz kart (`#FFFFFF`), özel mesajlar `#F3E8FF` ve sistem duyuruları ortalanmış rozet olarak çizilir.
- **Sunucu (`Dark NOC Server`):** Sol `300px` koyu `#0F172A` kontrol rayı + sağda yüksek kontrastlı `#090D16` paket yayın konsolu ve altta sistem duyuru çubuğu.

## Son Güncelleme — Neler Değişti (v3.0)?
- **İki Farklı Özgün Mimarisi Tasarlandı:** Üst bar kaldırılarak `ChatClient` için kenar çubuklu Messenger (`MessengerControls.cs`), `ChatServer` için koyu NOC konsol (`NocControls.cs`) mimarileri kuruldu.
- **Canlı TCP Döngü Testi (E2E):** Gerçek `TcpListener` + 2 eşzamanlı `TcpChatClient` (`Utku` & `Zeynep`) üzerinden genel yayın, özel DM, sistem duyurusu ve erişilemeyen port hata yönetimi uçtan uca test edildi.

## Ekran Görüntüleri

### Pulse NOC Sunucu Konsolu (Aktif İstemciler ve Paket Logu)
![ChatServer Ekranı](docs/screenshot-1.png)

### Pulse Messenger İstemcisi (Kenar Çubuğu, Balonlar ve Sistem Duyurusu)
![ChatClient Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Varsayılan yerel ağ bağlantısı `127.0.0.1:5000` adresidir; yerel ağdaki farklı bir makine için sunucu IP adresi değiştirilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
