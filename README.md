# 🍽️ RestaurantApp - Restoran Yönetim Sistemi

Modern ve kapsamlı bir restoran yönetim sistemi. ASP.NET Core teknolojileri ile geliştirilmiş, N-katmanlı mimari yapısına sahip bir web uygulaması.

## 📋 İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Teknolojiler](#teknolojiler)
- [Mimari Yapı](#mimari-yapı)
- [Kurulum](#kurulum)
- [Veritabanı Yapılandırması](#veritabanı-yapılandırması)
- [Kullanım](#kullanım)
- [Proje Yapısı](#proje-yapısı)
- [API Endpoints](#api-endpoints)
- [Katkıda Bulunma](#katkıda-bulunma)

## 🎯 Proje Hakkında

RestaurantApp, restoran işletmelerinin günlük operasyonlarını yönetmek için geliştirilmiş kapsamlı bir web uygulamasıdır. Sipariş yönetimi, masa takibi, menü düzenleme, rezervasyon ve raporlama gibi temel restoran operasyonlarını dijital ortamda yönetmenizi sağlar.

## ✨ Özellikler

- 📦 **Sipariş Yönetimi**: Siparişleri oluşturma, güncelleme ve takip etme
- 🪑 **Masa Yönetimi**: Masaların durumunu izleme ve yönetme
- 📋 **Menü Yönetimi**: Ürün ve kategorileri dinamik olarak düzenleme
- 📅 **Rezervasyon Sistemi**: Müşteri rezervasyonlarını yönetme
- 🛒 **Sepet Sistemi**: Müşteri siparişlerini sepete ekleme
- 💰 **Kasa Yönetimi**: Günlük kasa hareketlerini takip etme
- 📊 **Slider ve Banner Yönetimi**: Web sitesi görseller yönetimi
- 💬 **Müşteri Yorumları**: Testimonial yönetimi
- 📱 **Gerçek Zamanlı Bildirimler**: SignalR ile anlık güncellemeler
- 🔄 **RESTful API**: Modern API mimarisi
- 🎨 **Modern UI**: Responsive ve kullanıcı dostu arayüz

## 🛠️ Teknolojiler

### Backend
- **ASP.NET Core 6.0+** - Web API ve Web UI
- **Entity Framework Core** - ORM (Object-Relational Mapping)
- **SQL Server** - Veritabanı
- **AutoMapper** - Object mapping
- **SignalR** - Gerçek zamanlı iletişim
- **Swagger/OpenAPI** - API dokümantasyonu

### Frontend
- **ASP.NET Core MVC** - Web UI
- **Bootstrap** - UI Framework
- **JavaScript/jQuery** - Client-side scripting
- **SignalR Client** - Real-time updates

### Mimari & Pattern
- **N-Tier Architecture** - Katmanlı mimari
- **Repository Pattern** - Veri erişim katmanı
- **Dependency Injection** - Bağımlılık yönetimi
- **Generic Repository** - Tekrar kullanılabilir veri operasyonları
- **DTO Pattern** - Veri transfer nesneleri

## 🏗️ Mimari Yapı

Proje, N-katmanlı mimari prensiplerine göre organize edilmiştir:

```
RestaurantApp/
│
├── RestaurantApp.EntityLayer/          # Entity sınıfları ve veritabanı modelleri
│   ├── Entities/                       # Domain modelleri
│   └── Constants/                      # Sabit değerler
│
├── RestaurantApp.DataAccessLayer/      # Veri erişim katmanı
│   ├── Abstract/                       # Repository interface'leri
│   ├── Concrete/                       # DbContext
│   ├── EntityFramework/                # EF implementasyonları
│   ├── Repositories/                   # Generic repository
│   └── Migrations/                     # EF Migrations
│
├── RestaurantApp.BusinessLayer/        # İş mantığı katmanı
│   ├── Abstract/                       # Service interface'leri
│   └── Concrete/                       # Service implementasyonları
│
├── RestaurantApp.DtoLayer/             # Data Transfer Objects
│   ├── ProductDto/
│   ├── CategoryDto/
│   ├── OrderDto/
│   └── ...
│
├── RestaurantAppApi/                   # Web API Projesi
│   ├── Controllers/                    # API Controllers
│   ├── Hubs/                          # SignalR Hubs
│   ├── Mapping/                       # AutoMapper Profiles
│   └── Program.cs                     # API Startup
│
└── RestaurantAppWebUI/                 # Web UI Projesi
    ├── Controllers/                    # MVC Controllers
    ├── Views/                         # Razor Views
    ├── wwwroot/                       # Static files
    └── Program.cs                     # UI Startup
```

## 📦 Kurulum

### Gereksinimler

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) veya üzeri
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB, Express veya Full)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) veya [Visual Studio Code](https://code.visualstudio.com/)

### Adımlar

1. **Projeyi klonlayın**
```bash
git clone https://github.com/BerkayKismet/RestaurantApp.git
cd RestaurantApp
```

2. **Bağımlılıkları yükleyin**
```bash
dotnet restore
```

3. **Veritabanı bağlantı ayarlarını yapılandırın**

`RestaurantAppApi/appsettings.json` dosyasını düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=RestaurantAppDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

4. **Veritabanını oluşturun**

```bash
cd RestaurantApp.DataAccessLayer
dotnet ef database update
```

Veya Package Manager Console'da:
```powershell
Update-Database
```

5. **Projeyi çalıştırın**

**API'yi çalıştırın:**
```bash
cd RestaurantAppApi
dotnet run
```

**Web UI'yi çalıştırın:** (Yeni terminal)
```bash
cd RestaurantAppWebUI
dotnet run
```

## 🗄️ Veritabanı Yapılandırması

### Connection String Ayarları

Veritabanı bağlantı bilgilerinizi `appsettings.json` dosyasında güncelleyin:

**SQL Server (Windows Authentication):**
```json
"Server=localhost;Database=RestaurantAppDb;Trusted_Connection=True;TrustServerCertificate=True"
```

**SQL Server (SQL Authentication):**
```json
"Server=localhost;Database=RestaurantAppDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
```

**LocalDB:**
```json
"Server=(localdb)\\mssqllocaldb;Database=RestaurantAppDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### Migration İşlemleri

Yeni migration oluşturmak için:
```bash
dotnet ef migrations add MigrationName --project RestaurantApp.DataAccessLayer
```

Veritabanını güncellemek için:
```bash
dotnet ef database update --project RestaurantApp.DataAccessLayer
```

## 🚀 Kullanım

### API'ye Erişim

API çalıştırıldıktan sonra Swagger UI üzerinden test edebilirsiniz:
```
https://localhost:7136/swagger
```
veya HTTP üzerinden:
```
http://localhost:5111/swagger
```

### Web UI'ye Erişim

Web UI çalıştırıldıktan sonra tarayıcınızdan:
```
https://localhost:7244
```
veya HTTP üzerinden:
```
http://localhost:5092
```

### SignalR Hub'ı

SignalR hub'ına bağlanmak için:
```
https://localhost:7136/signalrhub
```

## 📁 Proje Yapısı

### Entity Layer
Domain modellerini ve veritabanı entity'lerini içerir:
- `Product`, `Category`, `Order`, `OrderDetail`
- `Booking`, `MenuTable`, `Basket`
- `About`, `Contact`, `Feature`, `Slider`
- `SocialMedia`, `Testimonial`, `MoneyCase`

### Data Access Layer
Veri erişim mantığını içerir:
- Generic Repository pattern
- Entity Framework DbContext
- Repository interface'leri
- EF implementasyonları

### Business Layer
İş mantığı ve validasyon:
- Service interface'leri
- Business logic implementation
- Validation rules

### DTO Layer
Veri transfer nesneleri:
- Create, Update, Get, Result DTO'ları
- API request/response modelleri

### API Layer
RESTful Web API:
- CRUD operasyonları
- SignalR hub'ları
- AutoMapper yapılandırması
- CORS politikaları

### Web UI Layer
Kullanıcı arayüzü:
- MVC Controllers
- Razor Views
- Client-side scripts
- Static files

## 🔌 API Endpoints

### Products
```
GET    /api/Product              # Tüm ürünleri getir
GET    /api/Product/{id}         # Belirli bir ürünü getir
POST   /api/Product              # Yeni ürün oluştur
PUT    /api/Product              # Ürün güncelle
DELETE /api/Product/{id}         # Ürün sil
```

### Categories
```
GET    /api/Category             # Tüm kategorileri getir
GET    /api/Category/{id}        # Belirli bir kategoriyi getir
POST   /api/Category             # Yeni kategori oluştur
PUT    /api/Category             # Kategori güncelle
DELETE /api/Category/{id}        # Kategori sil
```

### Orders
```
GET    /api/Order                # Tüm siparişleri getir
GET    /api/Order/{id}           # Belirli bir siparişi getir
POST   /api/Order                # Yeni sipariş oluştur
PUT    /api/Order                # Sipariş güncelle
DELETE /api/Order/{id}           # Sipariş sil
```

### Booking
```
GET    /api/Booking              # Tüm rezervasyonları getir
GET    /api/Booking/{id}         # Belirli bir rezervasyonu getir
POST   /api/Booking              # Yeni rezervasyon oluştur
PUT    /api/Booking              # Rezervasyon güncelle
DELETE /api/Booking/{id}         # Rezervasyon sil
```

*Diğer endpoint'ler için Swagger dokümantasyonuna bakınız.*

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen şu adımları takip edin:

1. Projeyi fork edin
2. Feature branch'i oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Branch'inizi push edin (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 📧 İletişim

Proje Sahibi - [@github-BerkayKismet](https://github.com/BerkayKismet)

Proje Link: [https://github.com/BerkayKismet/RestaurantApp](https://github.com/BerkayKismet/RestaurantApp)


Bu proje, modern web teknolojilerini kullanarak kapsamlı bir restoran yönetim sistemi geliştirmek amacıyla oluşturulmuştur.
