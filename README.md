# YMH219-ChatApp — İstemci-Sunucu Chat Uygulaması (TCP/IP)

## Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `TcpListener` ve `TcpClient` kullanılarak geliştirilmiş, çoklu istemci destekli asenkron bir istemci-sunucu sohbet uygulamasıdır.

## Sınıf ve Mimari Yapı (OOP)
| Proje / Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `ChatMessage` | `ChatCommon/Models/ChatMessage.cs` | İstemci ve sunucu arasındaki JSON satır bazlı mesaj protokolü (`Join`, `Leave`, `Broadcast`, `Private`, `System`, `UserList`) |
| `TcpChatServer` | `ChatServer/Services/TcpChatServer.cs` | `TcpListener` ile çoklu istemci kabulü, mesaj yönlendirme, özel mesaj ve sistem duyurusu |
| `ConnectedClientInfo` | `ChatServer/Models/ConnectedClientInfo.cs` | Bağlı istemcinin kullanıcı adı, IP/port uç noktası ve bağlantı saati |
| `TcpChatClient` | `ChatClient/Services/TcpChatClient.cs` | `TcpClient` bağlantısı, `async/await` okuma/yazma döngüsü ve hata bildirimi |
| `ChatBubblePanel` | `ChatClient/UI/ChatBubblePanel.cs` | Gelen/giden mesaj balonları, özel mesaj ve sistem rozeti çizimi |

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / `.NET 8.0` (`net8.0` ortak kütüphane + `net8.0-windows` WinForms uygulamaları)
- **Ağ İletişimi:** `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`), `StreamReader`/`StreamWriter`, `async/await`
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-ChatApp.git`
2. `YMH219-ChatApp.sln` dosyasını açın; önce `ChatServer` projesini, ardından bir veya daha fazla `ChatClient` örneğini başlatın.

### .NET CLI ile Çalıştırma
```bash
# Terminal 1 — Sunucu
dotnet run --project ChatServer/ChatServer.csproj

# Terminal 2 — İstemci 1
dotnet run --project ChatClient/ChatClient.csproj -- --user Utku

# Terminal 3 — İstemci 2
dotnet run --project ChatClient/ChatClient.csproj -- --user Zeynep
```

## Uygulamanın Temel Özellikleri
- **Sunucu (`ChatServer`):** Port belirleme, `Başlat`/`Durdur`, bağlı istemcileri kullanıcı adı/IP/bağlantı saatiyle listeleme, tüm istemcilere **Sistem Duyurusu** gönderme ve logları `.txt` olarak kaydetme.
- **İstemci (`ChatClient`):** Kullanıcı adı ile bağlanma, `Bağlan`/`Kes`, genel oda (`Herkes`) ve seçili kullanıcıya **Özel Mesaj (DM)** gönderimi, zaman damgalı mesaj akışı ve sohbet geçmişini `.txt` dosyasına kaydetme.
- **Hata Yönetimi:** Sunucu kapalıyken bağlanma denemelerinde veya ağ kesintilerinde uygulama çökmeden kullanıcıya bilgi verilir.

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Üst bar kaldırılarak her iki uygulamaya işlevine uygun ayrı yerleşim verildi:
  - `ChatClient`: Sol koyu kenar çubuğunda (`#161B2E`) bağlantı ve oda/kullanıcı listesi, sağda sohbet balonları ve mesaj gönderme alanı.
  - `ChatServer`: Sol koyu kontrol rayında (`#0F172A`) sunucu istatistikleri ve bağlı istemci listesi, sağda (`#090D16`) log konsolu ve alt duyuru çubuğu.
- Yerel döngü adresi (`127.0.0.1`) üzerinden canlı sunucu + 2 istemci bağlantısı, genel yayın, özel mesaj, duyuru ve ulaşılamayan port hata yönetimi test edilerek doğrulandı.

## Ekran Görüntüleri

### Sunucu Uygulaması (`ChatServer` — Bağlı İstemciler ve Paket Kayıtları)
![ChatServer Ekranı](docs/screenshot-1.png)

### İstemci Uygulaması (`ChatClient` — Çoklu Kullanıcı Mesajlaşması)
![ChatClient Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.
- Varsayılan bağlantı adresi yerel test için `127.0.0.1:5000` olarak ayarlanmıştır; aynı yerel ağdaki başka bir cihaz için sunucu IP'si değiştirilebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (`YMH 219`)
