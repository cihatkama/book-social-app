# Frontend Rehberi

.NET bilen, React'e yeni başlayan biri için. Örnekler bu depodaki gerçek dosyalardır.

## .NET karşılıkları

| React tarafı | .NET'te benzeri |
| --- | --- |
| Bileşen (`WorkList.tsx`) | Razor bileşeni veya partial view |
| `props` | Bileşene verilen parametreler |
| `routes.tsx` | `MapGet` ile yapılan adres eşlemesi |
| `useQuery` | Önbellekli, yeniden denemeli `HttpClient` çağrısı |
| `packages/api-client` | Üretilmiş, tipli servis istemcisi |
| `package.json` | `.csproj` ve `Directory.Packages.props` |

## Bir isteğin yolculuğu

Kullanıcı "satranç" arar:

1. [`SearchBox.tsx`](../apps/web/src/components/SearchBox.tsx) adresi `/tr/ara?q=satranç` yapar. Arama metni adreste durduğu için sayfa paylaşılabilir ve geri düğmesi çalışır.
2. [`routes.tsx`](../apps/web/src/routes.tsx) bu adres için `SearchPage` bileşenini gösterir.
3. [`SearchPage.tsx`](../apps/web/src/pages/SearchPage.tsx) `useQuery` ile veriyi ister. Yükleniyor, hata ve sonuç durumlarının her biri ekranda karşılığını bulur.
4. Veri gelince React bileşeni yeniden çalıştırır ve yalnız değişen yerleri günceller. Ekranı elle güncelleyen kod yazmayız.

## Bilmen gereken dört kural

1. **Bileşen bir işlevdir.** Aynı girdiyle aynı ekranı döndürür. İçinde doğrudan istek atılmaz, bunun için `useQuery` kullanılır.
2. **`use` ile başlayan işlevler (hook) her zaman bileşenin en üstünde çağrılır**, `if` veya döngü içinde değil. `npm run lint` bunu denetler.
3. **Listelerde `key` gerekir.** React hangi satırın hangisi olduğunu bununla bilir. Sıra numarası yerine kaydın `id` değerini kullan.
4. **Durumu en az yerde tut.** Sunucudan gelen veri `useQuery`'de, sayfanın konumu adreste durur. `useState` yalnız geriye kalanlar içindir; örneği [`Cover.tsx`](../apps/web/src/components/Cover.tsx).

## Klasörler

```text
apps/web/src/
  pages/        Adresi olan ekranlar
  components/   Birden çok yerde kullanılan parçalar
  paths.ts      Türkçe ve İngilizce adresler
  language.ts   Sayfanın dili ve t() metin işlevi
  styles.css    Renkler ve görünüm; renkler dosyanın başındaki değişkenlerden gelir
```

## Alıştırma

Kitap sayfasına baskı sayısını ekle: `WorkPage.tsx` içindeki "Baskılar" başlığının yanına `editions.length` yaz. Sonra metni `packages/i18n` üzerinden iki dile taşı ve çoğul biçimi için `search.count` örneğine bak.

Kaynak: [react.dev/learn](https://react.dev/learn).
