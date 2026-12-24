# Geliştirme Ortamı

## Gerekenler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 24 LTS](https://nodejs.org)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (veritabanı ve testler için, açık olmalı)

## Çalıştırma

Depo klasöründe, bir kez:

```shell
npm install
```

Her çalışmada, iki ayrı terminalde:

```shell
docker compose up -d --wait
dotnet run --project src/Api
```

```shell
npm run dev
```

Uygulama <http://localhost:5173> adresinde açılır. Geliştirme ortamında veritabanı tabloları sunucu başlarken kendiliğinden güncellenir. 5432 bağlantı noktası doluysa bilgisayarında başka bir PostgreSQL çalışıyordur; onu durdur.

## Kontroller

```shell
dotnet test
npm test
npm run lint
npm run typecheck
```

Aynı kontroller her pull request'te GitHub'da da çalışır.

## Sık yapılan işler

**API'yi değiştirdim.** `dotnet build` API tanımını, `npm run generate` TypeScript istemcisini yeniler. İki dosyayı da değişikliğinle birlikte kaydet. Web tarafında uyumsuz kalan yerleri `npm run typecheck` gösterir.

**Veri modelini değiştirdim.**

```shell
dotnet tool restore
dotnet ef migrations add DegisikliginAdi -p src/Modules/Catalog -s src/Api -c CatalogDbContext -o Data/Migrations
```

**Yeni metin ekledim.** Metni `packages/i18n/locales` altındaki her dile ekle. Eksik kalırsa `npm test` hangi anahtar olduğunu söyler.

**Veritabanını sıfırlamak istiyorum.** `docker compose down -v` yerel verinin tamamını siler.
