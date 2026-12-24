# Yazılım Tasarım Dokümanı

Sürüm 0.2 (taslak), 24 Aralık 2026. Dayanağı: [İster dokümanı](01-isterler.md). Kararların gerekçeleri [karar kayıtlarında](kararlar/README.md).

## 1. Genel bakış

```mermaid
flowchart LR
  Web["Web uygulaması<br/>React"] --> API
  Mobil["Mobil uygulama<br/>React Native, Expo"] --> API
  API["Sunucu<br/>ASP.NET Core, .NET 10"] --> DB[("PostgreSQL")]
  API --> Kaynak["Dış kitap kaynakları"]
  API --> Eposta["E-posta servisi"]
```

| Katman | Teknoloji |
| --- | --- |
| Sunucu | .NET 10, ASP.NET Core, Entity Framework Core |
| Veritabanı | PostgreSQL 18 |
| Web | React, TypeScript, React Router, Vite |
| Mobil | React Native, Expo, TypeScript |
| Test | xUnit, Testcontainers (gerçek PostgreSQL ile), Playwright |
| Otomasyon | GitHub Actions, Docker |

## 2. Sunucu mimarisi

Tek uygulama olarak yayımlanan, içeride modüllere ayrılmış bir yapı (modüler monolit).

| Modül | Sorumluluğu | Sahip olduğu tablolar |
| --- | --- | --- |
| `Identity` | Üyelik, giriş, profil, engelleme | `users`, `user_blocks` |
| `Catalog` | Eser, baskı, yazar, arama, dış kaynaktan veri alma | `works`, `editions`, `authors`, `work_authors`, `external_refs` |
| `Community` | Yorum, inceleme, alıntı, takip, duvar, akış | `posts`, `work_follows`, `author_follows`, `user_follows` |
| `Reading` | Okuma durumu, sayfa kaydı, raporlar | `readings`, `reading_logs` |
| `Clubs` | Kulüp, üyelik, kulüp kitabı, tartışma | `clubs`, `club_members`, `club_readings`, `club_topics`, `club_messages` |
| `Moderation` | Şikâyet, kaldırma kararı | `reports`, `moderation_actions` |

Kurallar:

- Bir modül başka modülün tablosuna doğrudan yazmaz; o modülün herkese açık arayüzünü çağırır.
- Okuma için tek istisna akış ve duvar sorgularıdır: `Community`, performans için `Catalog` tablolarını yalnız okuyarak birleştirir.
- Bu kurallar mimari testlerle denetlenir.

### Depo yapısı

```text
src/
  Api/                  Uygulamanın giriş noktası
  Modules/
    Identity/  Catalog/  Community/  Reading/  Clubs/  Moderation/
tests/
apps/
  web/                  React
  mobile/               Expo
packages/
  api-client/           API tanımından otomatik üretilen TypeScript istemcisi
  i18n/                 Web ve mobilin ortak dil dosyaları
docs/
```

## 3. Veri modeli

```mermaid
erDiagram
  WORKS ||--o{ EDITIONS : "baskıları"
  WORKS ||--o{ WORK_AUTHORS : ""
  AUTHORS ||--o{ WORK_AUTHORS : ""
  USERS ||--o{ POSTS : "yazar"
  WORKS ||--o{ POSTS : "hakkında"
  EDITIONS |o--o{ POSTS : "isteğe bağlı"
  USERS ||--o{ WORK_FOLLOWS : ""
  WORKS ||--o{ WORK_FOLLOWS : ""
  USERS ||--o{ AUTHOR_FOLLOWS : ""
  AUTHORS ||--o{ AUTHOR_FOLLOWS : ""
  USERS ||--o{ USER_FOLLOWS : "takip eder"
  USERS ||--o{ REPORTS : "bildirir"
  USERS ||--o{ READINGS : "okur"
  WORKS ||--o{ READINGS : ""
  READINGS ||--o{ READING_LOGS : "günlük kayıt"
  CLUBS ||--o{ CLUB_MEMBERS : ""
  USERS ||--o{ CLUB_MEMBERS : ""
  CLUBS ||--o{ CLUB_READINGS : "okuduğu kitaplar"
  WORKS ||--o{ CLUB_READINGS : ""
  CLUBS ||--o{ CLUB_TOPICS : ""
  CLUB_TOPICS ||--o{ CLUB_MESSAGES : ""
```

### Katalog

| Tablo | Önemli alanlar |
| --- | --- |
| `works` | `id`, `original_title`, `first_publish_year`, `source_edition_count`, `search_text` (bütün adlar ve yazarlar, sadeleştirilmiş). Puan alanları inceleme özelliğiyle eklenir |
| `editions` | `id`, `work_id`, `title`, `language`, `isbn13` (tekil, boş olabilir), `publisher`, `page_count`, `cover_url`, `search_title` |
| `authors` | `id`, `name`, `birth_year`, `death_year`, `search_name` |
| `work_authors` | `work_id`, `author_id`, `role`, `position` |
| `external_refs` | `source`, `external_id`, `entity_type`, `entity_id` |
| `external_searches` | `source`, `query`, `language`, `searched_at`; aynı aramayı 7 gün içinde kaynağa yeniden sormamak için |

Yorum, inceleme, alıntı ve takip **esere** bağlanır, baskıya değil. Böylece bir kitabın Türkçe ve İspanyolca okurları aynı sayfada buluşur.

### Paylaşımlar

Yorum, inceleme ve alıntı tek `posts` tablosunda tutulur, çünkü duvar, akış, şikâyet ve silme üçü için de aynı çalışır.

| Alan | Açıklama |
| --- | --- |
| `id` | UUIDv7, oluşturulma sırasıyla uyumlu |
| `type` | `comment`, `review`, `quote` |
| `user_id`, `work_id` | Zorunlu |
| `edition_id`, `page_number` | Yalnız alıntıda, isteğe bağlı |
| `title`, `rating` | Yalnız incelemede, isteğe bağlı; puan 1-10 |
| `body` | Düz metin. Sınır: yorum 2.000, inceleme 20.000, alıntı 1.000 karakter |
| `language` | Paylaşımın dili |
| `has_spoiler` | Sürpriz bozan işareti |
| `status` | `visible`, `removed` |
| `created_at`, `updated_at` | UTC |

Veritabanı kısıtları:

- `(user_id, work_id)` incelemelerde tekildir (yalnız `type = 'review'` için kısmi tekil dizin).
- Türe uymayan alanlar kontrol kısıtıyla engellenir.
- Duvar için `(user_id, id desc)`, kitap sayfası için `(work_id, type, id desc)` dizinleri bulunur.

Üye kendi paylaşımını silince kayıt kalıcı olarak silinir. Moderatör kaldırınca `removed` olur ve itiraz için saklanır; saklama süresi yayından önce belirlenecek.

### Okuma takibi

| Tablo | Önemli alanlar |
| --- | --- |
| `readings` | `id`, `user_id`, `work_id`, `edition_id` (isteğe bağlı), `status`, `started_on`, `finished_on`, `page_count` (isteğe bağlı) |
| `reading_logs` | `reading_id`, `logged_on`, `pages_read`; `(reading_id, logged_on)` tekil |

- `status`: `want_to_read`, `reading`, `finished`, `abandoned`.
- Bir üyenin bir eserde aynı anda en fazla bir açık okuması olur (`want_to_read` veya `reading`, kısmi tekil dizin). Kitabı yeniden okumak yeni satır açar.
- Üyenin kitap için güncel durumu en son okumasıdır.
- `logged_on` saat içermeyen bir tarihtir ve üyenin saat dilimine göre belirlenir. Bunun için `users` tablosunda `time_zone` tutulur.

### Kitap kulüpleri

| Tablo | Önemli alanlar |
| --- | --- |
| `clubs` | `id`, `name`, `description`, `language`, `join_policy` (`open`, `approval`), `status` |
| `club_members` | `club_id`, `user_id`, `role` (`owner`, `moderator`, `member`), `status` (`pending`, `active`, `banned`) |
| `club_readings` | `id`, `club_id`, `work_id`, `starts_on`, `ends_on` |
| `club_topics` | `id`, `club_id`, `club_reading_id` (isteğe bağlı), `author_id`, `title` |
| `club_messages` | `id`, `topic_id`, `author_id`, `body`, `has_spoiler`, `status` |

Kulüp mesajları `posts` tablosuna girmez: bir esere bağlı olmaları gerekmez, görünürlükleri üyeliğe bağlıdır ve üyenin duvarında gösterilmezler.

`reports` tablosu şikâyet edilen şeyi `target_type` (`post`, `club_message`, `club`, `user`) ve `target_id` ile gösterir.

## 4. Önemli akışlar

### 4.1 Arama ve kitap verisi

```mermaid
sequenceDiagram
  actor K as Kullanıcı
  participant A as Sunucu
  participant D as Veritabanı
  participant X as Dış kaynak
  K->>A: "suc ve ceza" ara
  A->>D: Yerel katalogda ara
  D-->>A: Sonuçlar
  alt Yerel sonuç yetersiz
    A->>X: Dış kaynakta ara (süre sınırlı)
    X-->>A: Kayıtlar
    A->>D: Eşleştir ve kaydet
  end
  A-->>K: Birleşik sonuç
```

- Dış kaynak yavaşlar veya hata verirse yerel sonuçlar yine gösterilir.
- Kaynaklar `IBookCatalogProvider` arayüzünün arkasındadır; kaynak değişince geri kalan kod etkilenmez.
- Kayıtlar önce dış kimlikle eşleştirilir. Kimlik yeniyse, aynı adlı bir yazar **ve** aynı ISBN ya da aynı başlık varsa otomatik birleştirilir (büyük harf ve aksan farkı gözetilmez). Diğer durumlarda ayrı eser olarak kalır.
- Kaynağa 10'dan az yerel sonuç varken sorulur ve 8 saniyeden fazla beklenmez. Denemelerde yanıtı 1 ile 5 saniye arasında sürdü, bir kez de süre aşıldı. N-01 hız hedefi bu ilk aramalarda tutmaz; çözümü toplu veriyi önceden yüklemektir ve yayından önce ele alınacak.

**Kaynak seçimi:** Kalıcı katalog için ilk aday Open Library. Internet Archive, bu veriler üzerinde [yeni bir hak iddia etmediğini](https://openlibrary.org/developers/licensing) belirtiyor ama bazı katkılarda mevcut haklar olabileceğini de ekliyor. Google Books ise genel koşullarında, açık izin yoksa içerikten [veritabanı oluşturmayı ve kalıcı kopya tutmayı yasaklıyor](https://developers.google.com/terms/); ayrıca uygulamadan [ücret alınmasına izin vermiyor](https://developers.google.com/books/terms.html). Bu yüzden Google Books'a yalnız yedek ve kalıcı kayıt yapmayan bir kaynak olarak bakıyoruz.

**Türkçe kapsam testi (24 Aralık 2026):** Bilinen 18 Türk romanı ve 7 çeviri kitap Open Library'de arandı.

| Ölçüt | Sonuç |
| --- | --- |
| Kitap bulundu | 25 / 25 |
| Türkçe baskı olarak etiketlenmiş | 24 / 25 (*Serenad* kaydında dil bilgisi yok) |
| Bakılan baskılarda ISBN var | 20 / 25 |
| Bakılan baskılarda kapak var | 16 / 25 |
| Aynı kitap birden çok eser kaydına bölünmüş | 14 / 25 |

Her kitapta ilk beş sonuca ve her sonucun öne çıkan tek baskısına bakıldı; ISBN ve kapak oranı gerçekte daha yüksek olabilir. Örnek yalnız tanınmış kitaplardan oluştuğu için yeni çıkan veya az bilinen kitapların kapsamı hâlâ bilinmiyor.

Sonuç: Open Library başlangıç kaynağı olarak yeterli. Asıl sorun eksik kitap değil, yinelenen kayıtlar. Bu nedenle:

- Aynı yazar ve aynı başlığa sahip kayıtlar alınırken birleştirilir. İlk denemede *Tutunamayanlar*'ın altı kaydı teke indi. Yazar adı farklı yazılmış olanlar (örnek: "Dostoyevski" ve "Достоевский") ayrı kalır, bunları moderatör birleştirir (F-14).
- Yazar adları kaynaktaki alfabeyle gelir, bu yüzden Türkçe arayüzde Kiril adlar görünebilir. Yazarın dile göre adını saklamak sonraki adımlarda eklenecek.
- Kapağı olmayan kitaplar için başlık ve yazar adından üretilen bir kapak gösterilir.
- Dil bilgisi olmayan baskılar aramadan elenmez.

### 4.2 Arama metni ve diller

- Aranan metin ve katalog metni aynı işlevle sadeleştirilir: Unicode normalleştirme, küçük harf, aksan kaldırma.
- Türkçe `I/ı/İ/i` harfleri ortak bir harfe indirgenir. Sunucunun bölgesel ayarına bağlı büyük/küçük harf dönüşümü kullanılmaz.
- Yazım hatalarına dayanıklılık için PostgreSQL `pg_trgm` kullanılır.
- **Bilinen sınır:** `pg_trgm` üçlü harf gruplarıyla çalıştığı için bir iki karakterlik Çince aramalarda zayıftır. Çince yayına alınmadan önce PGroonga veya ayrı bir arama motoru denenecek.

### 4.3 Duvar ve akış

- **Duvar:** Üyenin `posts` kayıtları, yeniden eskiye.
- **Akış:** Takip edilen üyelerin paylaşımları ile takip edilen eserlerin ve takip edilen yazarların eserlerinin paylaşımları. Aynı paylaşım bir kez döner. İstek anında sorgulanır, önceden kopyalanmaz. Bu ölçekte en basit çözüm budur.
- Engellenen üyelerin ve kaldırılan paylaşımların süzülmesi tek ortak sorgu katmanında yapılır, her listede tekrarlanmaz.
- Sayfalama, son görülen kaydın kimliğiyle yapılır; yeni paylaşım geldiğinde liste kaymaz.

### 4.4 Kimlik doğrulama

- ASP.NET Core Identity kullanılır.
- Web, JavaScript'in okuyamadığı `HttpOnly`, `Secure`, `SameSite` çerezle çalışır; değişiklik yapan isteklerde CSRF koruması uygulanır.
- Mobil, kısa ömürlü erişim anahtarı ve yenileme anahtarı kullanır; ikisi de telefonun güvenli deposunda tutulur.
- Giriş, üyelik, şifre sıfırlama ve paylaşım uçlarında istek sınırı bulunur.

### 4.5 Okuma raporları

- Raporlar istek anında `reading_logs` ve `readings` tablolarından hesaplanır. Bir üyenin yılda en çok birkaç yüz kaydı olacağı için önceden hesaplanmış tabloya gerek yok.
- Okunan sayfa `reading_logs` toplamından, biten kitap `finished_on` tarihinden sayılır.
- Hafta pazartesi başlar (ISO 8601).
- Yanıt hem dönem toplamlarını hem grafik için ara değerleri içerir: gün için kitaplar, hafta ve ay için günler, yıl için aylar.
- Uç yalnız oturum sahibinin verisini döndürür.

### 4.6 Kulüp yetkileri

- Her kulüp isteğinde üyelik ve rol sunucuda denetlenir; istemcinin düğmeyi gizlemesine güvenilmez.
- Onaylı kulübün konu ve mesajları üye olmayana `404` döner, adı ve açıklaması görünür.
- Kulüp yöneticisi yalnız kendi kulübünde yetkilidir. Site moderatörü şikâyet üzerine her kulübe müdahale edebilir.

## 5. API taslağı

Tüm yollar `/api/v1` altındadır. 🔒 giriş ister.

| Yöntem ve yol | İşlev |
| --- | --- |
| `POST /auth/register`, `/auth/login`, `/auth/logout`, `/auth/refresh` | Hesap |
| `POST /auth/forgot-password`, `/auth/reset-password`, `/auth/confirm-email` | Hesap kurtarma ve doğrulama |
| `GET /me`, `PATCH /me`, `DELETE /me` 🔒 | Kendi profilim, hesap silme |
| `GET /search/works?q=&lang=`, `GET /search/authors?q=&lang=` | Arama. `isPartial`, dış kaynağın yanıt vermediğini belirtir |
| `GET /works/{id}?lang=` | Kitap ve baskıları |
| `GET /works/{id}/posts?type=` | Kitabın paylaşımları |
| `GET /authors/{id}?lang=` | Yazar ve kitapları |
| `PUT` ve `DELETE /works/{id}/follow` 🔒 | Kitabı takip et, bırak |
| `PUT` ve `DELETE /authors/{id}/follow` 🔒 | Yazarı takip et, bırak |
| `POST /works/{id}/comments`, `/reviews`, `/quotes` 🔒 | Paylaşım ekle |
| `PATCH` ve `DELETE /posts/{id}` 🔒 | Kendi paylaşımımı düzenle, sil |
| `GET /users/{username}`, `GET /users/{username}/posts?type=` | Profil ve duvar |
| `GET /feed` 🔒 | Akışım |
| `PUT` ve `DELETE /users/{username}/follow` 🔒 | Üyeyi takip et, bırak |
| `GET /users/{username}/followers`, `/following` | Takipçiler, takip edilenler |
| `PUT /works/{id}/reading` 🔒 | Okuma durumunu belirle |
| `GET /users/{username}/readings?status=` | Okuma listeleri |
| `PUT` ve `DELETE /readings/{id}/logs/{date}` 🔒 | Günün sayfa kaydını yaz, sil |
| `GET /me/reading-report?period=day\|week\|month\|year&date=` 🔒 | Okuma raporu |
| `GET /clubs?q=`, `POST /clubs` 🔒 | Kulüp ara, kur |
| `GET`, `PATCH`, `DELETE /clubs/{id}` | Kulüp sayfası, düzenleme ve kapatma (yönetici) |
| `POST /clubs/{id}/join`, `/leave` 🔒 | Katıl, ayrıl |
| `GET /clubs/{id}/members`, `PATCH` ve `DELETE /clubs/{id}/members/{username}` 🔒 | Üyeleri yönet |
| `PUT /clubs/{id}/current-reading` 🔒 | Kulübün kitabını belirle |
| `GET` ve `POST /clubs/{id}/topics`, `/topics/{topicId}/messages` 🔒 | Tartışmalar |
| `PUT` ve `DELETE /users/{username}/block` 🔒 | Engelle, kaldır |
| `POST /reports` 🔒 | Şikâyet et |
| `GET /moderation/reports`, `POST /moderation/reports/{id}/resolve` 🔒 | Moderatör işlemleri |

- Hatalar `application/problem+json` biçimindedir ve sabit bir `code` içerir (örnek: `review_already_exists`). Kullanıcıya gösterilen metni istemci kendi dilinde üretir.
- API tanımı (OpenAPI) sunucudan üretilir, TypeScript istemcisi de ondan. Böylece web ve mobil, sunucuyla uyumsuz kalınca derleme hata verir.

## 6. Çok dillilik

- Ortak dil dosyaları `packages/i18n` içinde, dil başına ayrı klasördedir. Web ve mobil aynı dosyaları kullanır.
- `i18next` kullanılır; çoğul biçimler ile tarih ve sayılar tarayıcının `Intl` desteğine dayanır.
- Eksik çeviride İngilizce metin gösterilir. Otomatik kontrol, yayındaki dillerde eksik anahtar bulursa değişikliği durdurur.
- Dil kodları BCP 47 biçimindedir (`tr`, `zh-Hans`).
- Herkese açık sayfaların adresi dili içerir: `/tr/kitap/...`, `/en/book/...`. Arama motorları her dili ayrı bulabilir.
- Tasarımda metinlere fazladan yer bırakılır ve sabit genişlikli düğme kullanılmaz. Seçilen yazı tipi Türkçe ve Kiril harflerini kapsar; Çincede sistem yazı tipi kullanılır.

## 7. Ekranlar

```mermaid
flowchart TD
  Ana["Ana sayfa / Akış"] --> Arama["Arama sonuçları"]
  Arama --> Kitap["Kitap sayfası"]
  Arama --> Yazar["Yazar sayfası"]
  Yazar --> Kitap
  Kitap --> Yaz["Yorum, inceleme veya alıntı yaz"]
  Yaz --> Duvar["Duvar / Profil"]
  Kitap --> Duvar
  Ana --> Giris["Giriş / Üyelik"]
  Duvar --> Ayar["Ayarlar: profil, dil, hesap silme"]
  Ana --> Okuma["Okumalarım"]
  Kitap --> Okuma
  Okuma --> Rapor["Okuma raporu"]
  Ana --> Kulupler["Kulüpler"]
  Kulupler --> Kulup["Kulüp sayfası"]
  Kulup --> Konu["Konu ve mesajlar"]
```

| Ekran | İçerik |
| --- | --- |
| Ana sayfa | Üyeye akış; ziyaretçiye arama kutusu ve son paylaşımlar |
| Arama | Kitap ve yazar sekmeleri |
| Kitap | Kapak, künye, ortalama puan, takip düğmesi, okuma durumu; İncelemeler, Alıntılar, Yorumlar sekmeleri |
| Yazar | Kısa bilgi, takip düğmesi, kitap listesi |
| Duvar | Üye bilgisi, takip düğmesi, paylaşımları ve okuma listeleri |
| Okumalarım | Dört okuma durumu, bugünkü sayfa kaydı |
| Okuma raporu | Gün, hafta, ay, yıl seçimi; toplamlar ve grafik |
| Kulüpler | Kulüplerim, kulüp arama, yeni kulüp |
| Kulüp | Şu an okunan kitap, tartışma konuları, üyeler |
| Moderasyon | Bekleyen şikâyetler (yalnız web) |

Görsel tasarım, bu akış onaylandıktan sonra ayrı bir çalışma olarak hazırlanır.

## 8. Test ve yayın

| Test türü | Neyi doğrular |
| --- | --- |
| Birim | İş kuralları: tek inceleme, uzunluk sınırları, metin sadeleştirme, rapor dönemleri ve saat dilimi |
| Entegrasyon | API ve gerçek PostgreSQL birlikte, kulüp yetkileri dahil |
| Mimari | Modül sınırları |
| Uçtan uca | Üye ol, kitap bul, alıntı ekle, duvarda gör |

Her pull request'te derleme, testler ve çeviri kontrolü çalışır. Ana dala alınan sürüm önce deneme ortamına, onayla canlıya çıkar. Barındırma hizmeti 2. adımda maliyet ve sunucu konumuna göre seçilecek; Docker sayesinde belirli bir firmaya bağlı kalınmaz.

## 9. Yol haritası

| Adım | Bitiş | Çıktı |
| --- | --- | --- |
| 1. İster ve tasarım | 10 Ocak | Onaylı dokümanlar |
| 2. Temel sistem | 14 Şubat | Üyelik, arama, kitap ve yazar sayfaları, Türkçe ve İngilizce arayüz, ilk web yayını |
| 3. Sosyal özellikler ve okuma takibi | 28 Mart | Üye, kitap ve yazar takibi, paylaşımlar, duvar, akış, moderasyon, okuma durumu ve sayfa kaydı |
| 4. Raporlar, kulüpler ve web yayını | 1 Mayıs | Okuma raporları, kitap kulüpleri, son testler |
| 5. Mobil | 1 Temmuz | Mobil uygulama, mağaza süreci |

- 15 Nisan kontrol noktasıdır: temel kulüp akışı çalışmıyorsa kulüpler web yayınından sonraya kayar.
- Google Play'in 14 günlük kapalı testi nedeniyle mobil test sürümü en geç Haziran başında hazır olmalıdır.
