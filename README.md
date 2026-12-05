# AppointmentApi — Randevu Yönetim REST API'si

Katmanlı mimari, rol tabanlı JWT kimlik doğrulama, zaman aralığı çakışma kontrolü, merkezi hata yönetimi ve birim testleri içeren üretim kalitesinde bir ASP.NET Core Web API projesidir.

## Teknoloji Yığını

- **Framework:** ASP.NET Core Web API
- **Veritabanı & ORM:** SQL Server + Entity Framework Core
- **Kimlik Doğrulama & Güvenlik:** JWT Bearer Authentication + BCrypt (`BCrypt.Net-Next`)
- **Doğrulama (Validation):** FluentValidation
- **Dokümantasyon:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
- **Test:** xUnit + Entity Framework Core InMemory

## Proje Klasör Mimarisi

```text
Randevu_Api/
├── AppointmentApi/
│   ├── Controllers/      # HTTP isteklerini karşılar, Service çağırır ve uygun durum kodunu döner
│   ├── Services/         # İş kuralları (çakışma kontrolü, şifre hashleme, JWT, yetki kontrolleri)
│   ├── DTOs/             # Dış dünyaya açık Request/Response modelleri (Entity izolasyonu)
│   ├── Entities/         # Veritabanı tablolarını temsil eden sınıflar
│   ├── Validators/       # FluentValidation doğrulama kuralları
│   ├── Data/             # AppDbContext, Fluent API yapılandırmaları ve EF Core Migration dosyaları
│   ├── Middlewares/      # GlobalExceptionMiddleware ile merkezi hata yakalama
│   ├── wwwroot/          # Tek sayfalık minimalist demo web arayüzü
│   └── Dockerfile        # Çok aşamalı .NET Docker imaj tanımı
├── AppointmentApi.Tests/ # Randevu çakışma mantığı için xUnit birim testleri
└── docker-compose.yml    # API ve SQL Server'ı tek komutta ayağa kaldıran Compose dosyası
```

## Öne Çıkan Teknik Özellikler

- **Katmanlı Mimari ve DTO Disiplini:** Entity sınıfları hiçbir zaman doğrudan API yanıtı olarak döndürülmez; `PasswordHash` gibi hassas alanlar gizlenir ve kayıt sırasında rol manipülasyonu (Over-posting) engellenir.
- **Zaman Aralığı Çakışma Kontrolü (`409 Conflict`):** Seçilen hizmetin `DurationMinutes` değerine göre bitiş saati (`EndTime`) otomatik hesaplanır; iptal edilmemiş (`Status != Cancelled`) ve zaman aralığı kesişen bir randevu varsa `409 Conflict` döndürülür.
- **Rol Bazlı Yetkilendirme ve Soft Delete:** `Customer` ve `Admin` rolleri desteklenir. Hizmet ekleme/silme ve kullanıcı rol yönetimi yalnızca `Admin` rolüne açıktır (`GET /api/users`, `PATCH /api/users/{id}/role` — Admin kendi rolünü düşüremez). Hizmet silme işlemi veritabanından fiziksel silmek yerine `IsActive = false` ile Soft Delete olarak uygulanır.
- **Sayfalama ve Filtreleme:** Kullanıcı randevuları `Skip` / `Take` ile veritabanı seviyesinde sayfalanır ve `status` (`Pending`, `Confirmed`, `Cancelled`) parametresiyle filtrelenebilir.
- **Merkezi Hata Yönetimi:** `GlobalExceptionMiddleware` beklenmedik hataları yakalayarak standart JSON hata formatında döner ve üretim (`Production`) ortamında Stack Trace bilgisini gizler.
- **Dahili Web Arayüzü:** `wwwroot/index.html` üzerinden tek sayfalık yerleşik bir demo arayüzü sunulur (`/` adresinde arayüz, `/swagger` adresinde Swagger dokümantasyonu çalışır). *Not: Projenin tüm ASP.NET Core backend kodu sıfırdan elle yazılmış olup, ön yüz yalnızca API'yi test ve sunum amacıyla vibe coding ile hazırlanmıştır.*

## API Endpoint Tablosu

| Method | URL | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Herkese Açık | Yeni kullanıcı kaydı ve JWT üretimi (`201 Created` / `409 Conflict`) |
| `POST` | `/api/auth/login` | Herkese Açık | Kullanıcı girişi ve JWT üretimi (`200 OK` / `401 Unauthorized`) |
| `GET` | `/api/services` | Herkese Açık | Yalnızca aktif (`IsActive = true`) hizmetleri listeler (`200 OK`) |
| `POST` | `/api/services` | `Admin` | Yeni hizmet oluşturur, FluentValidation doğrulamalı (`201 Created` / `400 Bad Request`) |
| `DELETE` | `/api/services/{id}` | `Admin` | Hizmeti soft-delete (`IsActive = false`) ile pasife çeker (`204 No Content` / `404 Not Found`) |
| `POST` | `/api/appointments` | Giriş Yapmış (`Customer`/`Admin`) | Token'dan kullanıcı kimliğiyle çakışma kontrollü randevu oluşturur (`201 Created` / `409 Conflict` / `400 Bad Request`) |
| `GET` | `/api/appointments/my` | Giriş Yapmış | Kullanıcının randevularını sayfalama (`page`, `pageSize`) ve `status` filtresiyle listeler (`200 OK`) |
| `PATCH` | `/api/appointments/{id}/cancel` | Randevu Sahibi veya `Admin` | Randevuyu iptal eder (`200 OK` / `403 Forbidden` / `404 Not Found`) |
| `GET` | `/api/users` | `Admin` | Tüm kullanıcıları listeler (`200 OK`) |
| `PATCH` | `/api/users/{id}/role` | `Admin` | Kullanıcının rolünü (`Customer` / `Admin`) günceller (`200 OK` / `400 Bad Request` / `404 Not Found`) |

## Kurulum ve Çalıştırma

### 1. Yapılandırma (`appsettings.Development.json`)

`AppointmentApi/appsettings.Development.json` dosyasını oluşturup kendi yerel SQL Server bağlantı cümlenizi ve en az 32 karakterlik JWT gizli anahtarınızı girin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AppointmentDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "EN_AZ_32_KARAKTERLIK_GIZLI_ANAHTAR_BURAYA",
    "Issuer": "AppointmentApi",
    "Audience": "AppointmentApiUsers",
    "ExpirationInMinutes": 60
  }
}
```

### 2. Bağımlılıklar, Veritabanı ve Çalıştırma

```powershell
# Bağımlılıkları yükle
dotnet restore

# Veritabanını oluştur / güncelle
cd AppointmentApi
dotnet ef database update

# API'yi başlat (Geliştirme ortamında /swagger arayüzü aktiftir)
dotnet run
```

### 3. Docker ile Çalıştırma

Proje kök dizininde Docker Compose kullanarak API ve SQL Server'ı tek komutta ayağa kaldırabilirsiniz (veritabanı ve tablolar uygulama başlangıcında EF Core migration'ları ile otomatik oluşturulur):

```powershell
docker compose up --build
```

- **Web Arayüzü & API:** `http://localhost:8080`
- **Swagger UI:** `http://localhost:8080/swagger`

### 4. Testleri Çalıştırma

```powershell
dotnet test AppointmentApi.Tests
```
