# Portfolio API

Kişisel portföy sitesi için .NET 8 ile geliştirilmiş REST API. Profil, kariyer, proje ve mesaj verilerini yönetir; ziyaretçi etkileşimlerini kaydedip istatistiklere dönüştürür.

Bu API'yi kullanan site ve yönetim paneli: [Portfolio_Frontend](https://github.com/Lawhoer/Portfolio_Frontend)

![Swagger arayüzünde proje endpoint'leri](screenshots/swagger.png)

## Özellikler

- Profil, kariyer, istatistik, proje, proje görseli, sosyal medya ve çalma listesi için CRUD endpoint'leri
- Taslak ve yayınlanmış proje ayrımı
- İletişim mesajları ve okundu takibi
- Dosya yükleme, geçici ve kalıcı silme
- Sayfa görüntüleme, proje ve sosyal medya tıklama analizleri
- JWT ile korunan yönetim endpoint'leri, BCrypt ile şifre saklama
- Merkezi hata yönetimi ve Serilog ile loglama
- Swagger dokümantasyonu

Analiz verilerinin yönetim panelindeki görünümü (örnek verilerle):

![Yönetim panelinde analiz ekranı](screenshots/dashboard.png)

## Teknolojiler

- .NET 8, ASP.NET Core Web API
- Entity Framework Core 8 (Code First), MS SQL Server
- AutoMapper, Serilog, NSwag
- JWT Bearer, BCrypt

## Mimari

| Katman | Görevi |
| --- | --- |
| `Portfoilo.API` | Controller'lar, middleware ve servis kayıtları |
| `Portfoilo.Business` | İş kuralları, servisler ve AutoMapper profili |
| `Portfoilo.DataAccess` | DbContext, repository'ler ve migration'lar |
| `Portfoilo.Entities` | Entity, DTO, ayar ve exception sınıfları |

Ortak CRUD işlemleri generic controller, servis ve repository sınıflarında toplanmıştır.

## Endpoint grupları

Tümü `/api` altındadır. Tam liste Swagger arayüzünde bulunur.

| Grup | İçerik |
| --- | --- |
| `/Admins` | Giriş, kayıt, şifre değiştirme |
| `/Profiles` | Profil ve ilişkili veriler |
| `/Careers`, `/Stats`, `/Socials`, `/Playlists` | Portföy içerikleri |
| `/Projects`, `/ProjectImages` | Projeler ve görselleri |
| `/ContactMessages` | İletişim mesajları |
| `/Files` | Dosya yükleme ve silme |
| `/PageEvents` | Etkileşim kaydı ve analizler |

## Kurulum

Gerekenler: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), SQL Server ve `dotnet-ef` aracı (`dotnet tool install --global dotnet-ef --version 8.0.22`).

1. Repoyu klonla:

   ```bash
   git clone https://github.com/Lawhoer/Portfolio_Api.git
   cd Portfolio_Api
   ```

2. `Portfoilo.API/appsettings.json` içinde `DefaultConnection` bağlantı cümlesini kendi SQL Server'ına göre düzenle.

3. Token imzalamak için en az 32 karakterlik rastgele bir anahtar tanımla. Anahtar repoda tutulmaz, tanımlanmazsa API başlamaz:

   ```bash
   dotnet user-secrets set "JwtSettings:Key" "<rastgele-anahtar>" --project Portfoilo.API
   ```

   Canlı ortamda bunun yerine `JwtSettings__Key` ortam değişkenini kullan.

4. Veritabanını oluştur ve API'yi çalıştır:

   ```bash
   dotnet ef database update --project Portfoilo.DataAccess --startup-project Portfoilo.API
   dotnet run --project Portfoilo.API
   ```

5. `http://localhost:5241/swagger` adresini aç ve `POST /api/Admins/register` ile ilk yöneticiyi oluştur.

## Yetkilendirme

`POST /api/Admins/login` bir JWT döndürür. Korumalı isteklerde bu token `Authorization: Bearer <token>` başlığıyla gönderilir.

| Erişim | Endpoint'ler |
| --- | --- |
| Herkese açık | Portföy içeriğini okuma, iletişim mesajı gönderme, etkileşim kaydı, giriş |
| Giriş gerekli | Ekleme, güncelleme, silme, dosya yükleme, mesajları okuma, analizler, yönetici işlemleri |

Yönetici kaydı yalnızca hiç yönetici yokken herkese açıktır. İlk yönetici oluşturulduktan sonra giriş gerektirir.

> CORS şu an tüm kaynaklara açıktır. Canlıya almadan önce kendi alan adınla sınırla.

## Geliştiren

[Eren Akıncı](https://github.com/Lawhoer)
