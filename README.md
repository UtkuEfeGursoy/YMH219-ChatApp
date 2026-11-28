# YMH 219 — İstemci-Sunucu Chat Uygulaması (TCP/IP)

## Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, `.NET 8` ve `System.Net.Sockets` (`TcpListener` / `TcpClient`) kullanılarak geliştirilmiş çok katmanlı istemci-sunucu sohbet uygulamasıdır. Sunucu tarafı Apple Console, istemci tarafı ise Apple Messages tasarım mimarisine uygun olarak geliştirilmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0` ortak protokol + `net8.0-windows` WinForms uygulamaları)
- **Ağ İletişimi:** `TcpListener`, `TcpClient`, `NetworkStream`, `StreamReader`, `StreamWriter`, `async/await`
- **Protokol:** Satır bazlı JSON serileştirme (`ChatCommon.Models.ChatMessage`)
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.sln` çözüm dosyasını Visual Studio 2022+ ile açın.
3. Çoklu başlangıç projesi olarak önce `ChatServer`, ardından bir veya daha fazla `ChatClient` örneğini çalıştırın.

### .NET CLI ile Çalıştırma
İki ayrı terminalde çalıştırın:
```bash
# Terminal 1 — Sunucu
dotnet run --project ChatServer/ChatServer.csproj

# Terminal 2 — İstemci
dotnet run --project ChatClient/ChatClient.csproj
```

## Uygulamanın Temel Özellikleri
- **Sunucu Uygulaması (`ChatServer`):** Port yapılandırması, `Sunucuyu Başlat`/`Durdur`, bağlı istemcilerin kullanıcı adı/IP/bağlantı zamanı listesi, zaman damgalı olay kaydı ve `.txt` log dışa aktarma.
- **İstemci Uygulaması (`ChatClient`):** Sunucu IP/Port ve kullanıcı adı ile bağlanma, `Bağlan` / `Mesaj Gönder` / `Bağlantıyı Kes` işlevleri, zaman damgalı sohbet akışı.
- **Asenkron Güncelleme & Hata Yönetimi:** Bağlantı kopmaları veya ulaşılamayan sunucu durumlarında uygulama çökmeden kullanıcıya bilgi verilir.
- **Ek Geliştirmeler:**
  - Birden fazla istemcinin aynı odaya katılması (`Herkes (Genel Oda)`)
  - Kullanıcı listesinden seçili kişiye **Özel Mesaj** gönderme
  - Sohbet ve sunucu geçmişini `.txt` dosyasına kaydetme

## Ekran Görüntüleri

### Sunucu Uygulaması (Bağlı İstemciler ve Canlı Kayıtlar)
![ChatServer Ekranı](docs/screenshot-1.png)

### İstemci Uygulaması (Bağlı Oturum ve Mesajlaşma)
![ChatClient Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Varsayılan yerel ağ testi için `127.0.0.1:5000` kullanılmaktadır; yerel ağdaki başka bir cihaz için sunucu IP adresi girilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
