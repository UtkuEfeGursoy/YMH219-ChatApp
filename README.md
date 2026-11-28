<div align="center">

# Pulse Messenger & NOC — İstemci-Sunucu Chat

**Asenkron TCP/IP (`TcpListener` / `TcpClient`) Çoklu İstemci Sohbet ve Sunucu Yönetimi**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![TCP/IP](https://img.shields.io/badge/Ağ-TcpListener%20%2F%20TcpClient-4F46E5?style=flat-square)](#)
[![NuGet](https://img.shields.io/badge/NuGet-Yok-64748B?style=flat-square)](#)

<br>

<img src="docs/screenshot-2.png" alt="ChatClient İstemci Ekranı" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `TcpListener` ve `TcpClient` kullanılarak geliştirilmiş, çoklu istemci destekli asenkron bir istemci-sunucu sohbet uygulamasıdır.

---

## Sınıf ve Mimari Yapı (OOP)

| Proje / Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `ChatMessage` | `ChatCommon/Models/ChatMessage.cs` | İstemci ve sunucu arasındaki JSON satır bazlı mesaj protokolü (`Join`, `Leave`, `Broadcast`, `Private`, `System`, `UserList`) |
| `TcpChatServer` | `ChatServer/Services/TcpChatServer.cs` | `TcpListener` ile çoklu istemci kabulü, mesaj yönlendirme, özel mesaj ve sistem duyurusu |
| `ConnectedClientInfo` | `ChatServer/Models/ConnectedClientInfo.cs` | Bağlı istemcinin kullanıcı adı, IP/port uç noktası ve bağlantı saati |
| `TcpChatClient` | `ChatClient/Services/TcpChatClient.cs` | `TcpClient` bağlantısı, `async/await` okuma/yazma döngüsü ve hata bildirimi |
| `ChatBubblePanel` | `ChatClient/UI/ChatBubblePanel.cs` | Gelen/giden mesaj balonları, özel mesaj ve sistem rozeti çizimi |

```mermaid
classDiagram
    class ServerForm
    class ClientForm
    class TcpChatServer {
        +Start()
        +Stop()
        +BroadcastSystemAnnouncementAsync()
    }
    class ConnectedClientInfo {
        +Username
        +EndPoint
        +ConnectedAt
    }
    class TcpChatClient {
        +ConnectAsync()
        +SendMessageAsync()
        +Disconnect()
    }
    class ChatMessage
    class ChatBubblePanel

    ServerForm --> TcpChatServer
    TcpChatServer "1" o-- "*" ConnectedClientInfo
    ClientForm --> TcpChatClient
    ClientForm --> ChatBubblePanel
    TcpChatServer ..> ChatMessage
    TcpChatClient ..> ChatMessage
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0` ortak protokol + `net8.0-windows` WinForms uygulamaları) |
| **Ağ İletişimi** | `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`), `async/await` |
| **Veri Aktarımı** | `StreamReader` / `StreamWriter` ile JSON satır protokolü |
| **Harici NuGet Paketi** | Yok |

---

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

---

## Uygulamanın Temel Özellikleri
- **Sunucu (`ChatServer`):** Port belirleme, `Başlat`/`Durdur`, bağlı istemcileri kullanıcı adı/IP/bağlantı saatiyle listeleme, tüm istemcilere **Sistem Duyurusu** gönderme ve logları `.txt` olarak kaydetme.
- **İstemci (`ChatClient`):** Kullanıcı adı ile bağlanma, `Bağlan`/`Kes`, genel oda (`Herkes`) ve seçili kullanıcıya **Özel Mesaj (DM)** gönderimi, zaman damgalı mesaj akışı ve sohbet geçmişini `.txt` dosyasına kaydetme.
- **Hata Yönetimi:** Sunucu kapalıyken bağlanma denemelerinde veya ağ kesintilerinde uygulama çökmeden kullanıcıya bilgi verilir.

---

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Üst bar kaldırılarak her iki uygulamaya işlevine uygun ayrı yerleşim verildi; canlı `127.0.0.1` döngü testinde 2 istemci yayını, özel DM, sistem duyurusu ve kapalı port hata yakalama doğrulandı.

| Uygulama / Bölge | Renk | Açıklama |
| :--- | :--- | :--- |
| **`ChatClient` Kenar Çubuğu** | `#161B2E` | Derin İndigo bağlantı formu ve çevrimiçi oda/kullanıcı listesi |
| **`ChatClient` Sohbet Sahnesi** | `#F1F5F9` / `#4F46E5` | Ferah açık zemin üzerinde İndigo sağ balonlar ve beyaz gelen kartlar |
| **`ChatServer` NOC Konsolu** | `#0F172A` / `#090D16` | Sol kontrol rayı, bağlı istemci kartları ve sağ log/duyuru terminali |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="ChatServer Ekranı" width="420"><br><sub>Sunucu Uygulaması (ChatServer — Bağlı İstemciler ve Loglar)</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="ChatClient Ekranı" width="420"><br><sub>İstemci Uygulaması (ChatClient — Çoklu Kullanıcı Mesajlaşması)</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- Varsayılan bağlantı adresi yerel test için `127.0.0.1:5000` olarak ayarlanmıştır; aynı yerel ağdaki başka bir cihaz için sunucu IP'si değiştirilebilir.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
