# PozitifSozluk

Bu proje, kullanıcıların başlıklar altında entry girebildiği basit bir sözlük (dictionary/forum) uygulamasıdır. ASP.NET Core ile geliştirilmiştir.

## Proje Katmanları

### 1. **PozitifSozluk.http**
Uygulamanın giriş noktasıdır (API). `Controllers` klasörü içinde kullanıcı, başlık ve entry işlemleri için controller'lar yer alır:
- `EntryController.cs`
- `TitleController.cs`
- `UserController.cs`

### 2. **PozitifSozluk.Business**
İş katmanıdır. Servisler ikiye ayrılmıştır:
- `Abstract`: Arayüzler (interface'ler)
- `Concrete`: Gerçek servis implementasyonları

### 3. **PozitifSozluk.DataAccess**
Veri erişim katmanıdır. MongoDB gibi veritabanlarıyla bağlantı buradan sağlanır.
- `Abstract/ IRepository.cs`: Genel repository arayüzü
- `Concrete/ Repository.cs`: Gerçek repository sınıfı

### 4. **PozitifSozluk.Models**
Model katmanıdır. Veritabanı nesneleri ve konfigürasyonlar burada yer alır.
- `Entry.cs`, `Title.cs`, `User.cs`: Veri modelleri
- `Configurations/`: Veritabanı ve JWT ayarları
- `ViewModels/`: Giriş işlemleri için kullanılan view modeller (`LoginViewModel.cs`)

## Kullanılan Teknolojiler

- ASP.NET Core Web API
- Katmanlı Mimari
- MongoDB
- JWT (JSON Web Token) ile kimlik doğrulama

## Kurulum

1. Bu repoyu klonlayın:
   ```bash
   git clone https://github.com/kullanici-adi/pozitif-sozluk.git
