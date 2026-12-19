# Portfoilo API

Kişisel portföy sitesi için .NET 8 ile geliştirilmiş REST API. Profil, kariyer, proje ve mesaj verilerini yönetir; ziyaretçi etkileşimlerini kaydedip istatistiklere dönüştürür.

Bu API'yi kullanan site ve yönetim paneli: [Portfoilo_Frontend](https://github.com/Lawhoer/Portfoilo_Frontend)

![Swagger arayüzünde proje endpoint'leri](screenshots/swagger.png)

## Özellikler

- Profil, kariyer, istatistik, proje, proje görseli, sosyal medya ve çalma listesi için CRUD endpoint'leri
- Taslak ve yayınlanmış proje ayrımı
- İletişim mesajları ve okundu takibi
- Dosya yükleme, geçici ve kalıcı silme
- Sayfa görüntüleme, proje ve sosyal medya tıklama analizleri
- JWT ile giriş, BCrypt ile şifre saklama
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
   git clone https://github.com/Lawhoer/PortfoiloApi.git
   cd PortfoiloApi
   ```

2. `Portfoilo.API/appsettings.json` içinde `DefaultConnection` bağlantı cümlesini kendi SQL Server'ına göre düzenle ve `JwtSettings:Key` için kendi anahtarını belirle.

3. Veritabanını oluştur ve API'yi çalıştır:

   ```bash
   dotnet ef database update --project Portfoilo.DataAccess --startup-project Portfoilo.API
   dotnet run --project Portfoilo.API
   ```

4. `http://localhost:5241/swagger` adresini aç.

> Geliştirme aşamasında çoğu endpoint'te yetkilendirme kapalıdır, yönetici kaydı ve CORS herkese açıktır. Canlıya almadan önce bunlar kapatılmalıdır.

## Geliştiren

[Eren Akıncı](https://github.com/Lawhoer)
