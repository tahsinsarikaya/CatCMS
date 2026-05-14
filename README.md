# CatCMS

Ýki mikroservisten oluþan bir içerik yönetim sistemi. 
Kullanýcý yönetimi ve içerik yönetimi birbirinden baðýmsýz servisler olarak tasarlandý. 
Her iki servis de Clean Architecture prensiplerine uygun þekilde geliþtirildi ve Docker Compose ile tek komutla ayaða kaldýrýlabiliyor.

---

## Mimari

Servisler katmanlý bir yapýda organize edildi:

- **Domain** — Entity'ler, interface'ler ve iþ kurallarýndan kaynaklanan exception'lar burada tanýmlanýr. Hiçbir dýþ baðýmlýlýðý yoktur.
- **Application** — Ýþ mantýðý bu katmanda yer alýr. Domain'e baðýmlýdýr, Infrastructure'dan habersizdir.
- **Infrastructure** — Veritabaný eriþimi, EF Core implementasyonlarý ve servisler arasý HTTP iletiþimi burada yapýlýr.
- **API** — Controller'lar, middleware ve baðýmlýlýk enjeksiyonu konfigürasyonu bu katmanda bulunur.

Bu yapý sayesinde iþ mantýðý altyapý detaylarýndan izole edilmiþ olur ve unit test yazýmý kolaylaþýr.

### Generic Repository Hakkýnda

Bu projede generic repository pattern bilinçli olarak kullanýlmadý. Her iki servis de tek bir entity'e sahip olduðundan soyutlama katmaný eklemek gereksiz karmaþýklýk yaratýrdý. Daha büyük ve çok entity'li bir sistemde `IRepository<T, TKey>` ile `BaseEntity<TKey>` yaklaþýmý tercih edilirdi.

---

## Teknolojiler

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker & Docker Compose
- Swagger / Swashbuckle
- xUnit
- Moq
- FluentAssertions

---

## Servisler

### UserService
Kullanýcýlarýn oluþturulmasý, güncellenmesi, listelenmesi ve silinmesinden sorumludur. 
Silme iþlemi hard delete deðil soft delete olarak uygulanýr. Email adresi benzersizlik kontrolü uygulama katmanýnda yapýlýr.

| Method | Endpoint | Açýklama |
|--------|----------|----------|
| GET | /users | Tüm kullanýcýlarý listele |
| GET | /users/{id} | Belirli bir kullanýcýyý getir |
| POST | /users | Yeni kullanýcý oluþtur |
| PUT | /users/{id} | Kullanýcýyý güncelle |
| DELETE | /users/{id} | Kullanýcýyý sil (soft delete) |

### ContentService
Ýçeriklerin oluþturulmasý, güncellenmesi, listelenmesi ve silinmesinden sorumludur. 
Ýçerik oluþturulurken veya güncellenirken `createdBy` / `updatedBy` alanlarýndaki kullanýcý ID'si UserService üzerinden doðrulanýr. 
UserService eriþilemez durumdaysa iþlem reddedilir.

| Method | Endpoint | Açýklama |
|--------|----------|----------|
| GET | /contents | Tüm içerikleri listele |
| GET | /contents/{id} | Belirli bir içeriði getir |
| POST | /contents | Yeni içerik oluþtur |
| PUT | /contents/{id} | Ýçeriði güncelle |
| DELETE | /contents/{id} | Ýçeriði sil (soft delete) |

---

## Kurulum

### Gereksinimler

- Docker Desktop

### .env Dosyasý

Proje, veritabaný þifresini `.env` dosyasýndan okur. Reponun kök dizininde `.env` dosyasý bulunmaktadýr. Farklý bir þifre kullanmak istersen `.env.example` dosyasýný referans alabilirsin:

```
POSTGRES_USER=postgres
POSTGRES_PASSWORD=þifre_burada
```

### Çalýþtýrma

```bash
docker-compose up --build
```

Bu komut:
- PostgreSQL veritabanýný ayaða kaldýrýr
- Migration'larý otomatik olarak uygular, gerekli tablolarý oluþturur
- UserService ve ContentService'i baþlatýr

Servisler ayaða kalktýktan sonra Swagger arayüzlerine þu adreslerden ulaþabilirsin:

- **UserService:** http://localhost:5001/swagger
- **ContentService:** http://localhost:5002/swagger

### Durdurma

```bash
docker-compose down
```

Veritabaný verilerini de temizlemek istersen:

```bash
docker-compose down -v
```

---

## Servisler Arasý Ýletiþim

ContentService, içerik oluþtururken ve güncellerken `createdBy` / `updatedBy` alanýndaki kullanýcýnýn var olup olmadýðýný UserService'e HTTP isteði atarak doðrular. Bu iletiþim `IUserValidationService` interface'i üzerinden soyutlanmýþtýr — Infrastructure katmanýnda implement edilir, Application katmaný HTTP detaylarýndan habersizdir. Bu yaklaþým ayný zamanda unit testlerde UserService'i mock'lamayý mümkün kýlar.

---

## Testler

Her iki servis için uygulama katmaný unit testleri yazýlmýþtýr. Repository ve dýþ servis baðýmlýlýklarý Moq ile mock'lanýr, gerçek bir veritabaný veya çalýþan servis gerekmez.

```bash
dotnet test
```

---

## Güvenlik Notu

Veritabaný þifresi `docker-compose.yml` içine düz metin olarak yazýlmamýþtýr. Environment variable olarak tanýmlanýr ve `.env` dosyasýndan okunur. Production ortamýnda `.env` dosyasý versiyon kontrolüne eklenmemeli, Docker secrets veya bir secret yönetim aracý tercih edilmelidir.
