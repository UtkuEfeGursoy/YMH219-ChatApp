# YMH 219 — TCP Chat Server & Studio Messages (İstemci-Sunucu Chat)

## Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, `.NET 8` ve `System.Net.Sockets` (`TcpListener` / `TcpClient`) kullanılarak geliştirilmiş çok katmanlı istemci-sunucu sohbet sistemidir. **v2.0 Studio Pro** güncellemesiyle istemci tarafına modern sohbet balonları (`ChatBubblePanel`), sunucu tarafına ise tüm istemcilere **Sunucu Duyurusu Gönderme** özelliği eklenmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0` ortak protokol + `net8.0-windows` WinForms uygulamaları)
- **Ağ İletişimi:** `TcpListener`, `TcpClient`, `NetworkStream`, `StreamReader`, `StreamWriter`, `async/await`
- **Arayüz:** Özel GDI+ `StudioControls` + kaydırılabilir özel çizimli `ChatBubblePanel`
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
# Terminal 1 — Sunucu
dotnet run --project ChatServer/ChatServer.csproj

# Terminal 2 — İstemci 1
dotnet run --project ChatClient/ChatClient.csproj

# Terminal 3 — İstemci 2
dotnet run --project ChatClient/ChatClient.csproj -- --user Zeynep
```

## Uygulamanın Temel Özellikleri
- **Sunucu (`ChatServer`):** Port ayarı, `Sunucuyu Başlat`/`Durdur`, bağlı istemcilerin kullanıcı adı/IP/bağlantı zamanı listesi, **Duyuru Gönder**, canlı olay kaydı ve `.txt` log dışa aktarma.
- **İstemci (`ChatClient`):** Kullanıcı adı ile bağlanma, `Bağlan` / `Mesaj Gönder` / `Bağlantıyı Kes`, zaman damgalı sohbet balonları, genel oda ve kişiye özel DM desteği.
- **Hata Yönetimi:** Sunucu kapandığında veya bağlantı kurulamayınca uygulama çökmeden kullanıcıya bildirilir.

## Tasarım Mimarisi ve Metrikleri (Studio Pro UI)
- **Sunucu Konsolu:** 3'lü `StudioStatTile` (`Dinlenen Port`, `Bağlı İstemci`, `Kayıtlı Olay`), avatarlı istemci listesi ve duyuru çubuğu.
- **Sohbet Balonları (`ChatBubblePanel`):** Kendi mesajlarımız sağda Kraliyet Mavisi (`#2563EB`), diğer kullanıcılar solda baş harf avatarıyla (`#F1F5F9`), özel mesajlar Menekşe (`#EDE9FE`), sistem olayları ortalanmış kapsül rozet olarak çizilir.

## Değişiklik Geçmişi / Neler Değişti (v2.0)
- **Yeni Sunucu Özelliği:** `TcpChatServer.BroadcastSystemAnnouncementAsync` metodu ve sunucu arayüzüne canlı **Duyuru Gönder** alanı eklendi.
- **Sohbet Balonu Mimarisi:** İstemcideki düz `RichTextBox` kaldırılarak avatarlı, sağ/sol hizalı, özel mesaj ve sistem rozeti destekli `ChatBubblePanel` kontrolüne geçildi; `StudioControls` uygulandı.

## Ekran Görüntüleri

### Sunucu Uygulaması (2 Bağlı İstemci, KPI Kartları ve Duyuru)
![ChatServer Ekranı](docs/screenshot-1.png)

### İstemci Uygulaması (Çoklu Kullanıcı Sohbet Balonları)
![ChatClient Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Varsayılan yerel ağ bağlantısı `127.0.0.1:5000` adresidir; yerel ağdaki farklı bir cihaz için sunucu IP'si değiştirilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
