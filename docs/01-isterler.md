# İster Dokümanı

Sürüm 0.2 (taslak), 24 Aralık 2026. Hedef yayın: web 1 Mayıs 2027, mobil 1 Temmuz 2027.

## 1. Amaç

Okurların kitap ve yazar keşfettiği, okumalarını takip ettiği, kitaplar hakkında yorum, inceleme ve alıntı paylaştığı ve kitap kulüplerinde buluştuğu bir web ve mobil uygulama geliştirmek. Örnek alınan uygulamalar Goodreads ve 1000Kitap'tır.

Projenin üç hedefi var:

1. Profesyonel bir yazılım sürecini uçtan uca öğrenmek.
2. Gerçek kullanıcılara açılabilecek bir ürün çıkarmak.
3. Sonucu portfolyoda sergilemek.

## 2. Kullanıcı rolleri

| Rol | Tanım |
| --- | --- |
| Ziyaretçi | Üye olmadan arama yapar ve herkese açık içeriği okur. |
| Üye | Takip eder, içerik paylaşır, okumalarını kaydeder, kulüplere katılır, kendi duvarını yönetir. |
| Kulüp yöneticisi | Kurduğu kulübün üyelerini, kitabını ve tartışmalarını yönetir. |
| Moderatör | Şikâyetleri inceler, uygunsuz içeriği kaldırır, katalog kayıtlarını düzeltir. |

## 3. Terimler

Bu terimler kodda, arayüzde ve dokümanlarda aynı anlamda kullanılır.

| Terim | Kodda | Anlamı |
| --- | --- | --- |
| Kitap (eser) | `Work` | Dilden ve yayınevinden bağımsız eser. Örnek: *Suç ve Ceza*. |
| Baskı | `Edition` | Eserin belirli bir dilde ve yayınevinden çıkmış hâli. Kendi ISBN'i olur. |
| Yorum | `Comment` | Kitap hakkında başlıksız, kısa görüş. |
| İnceleme | `Review` | Kitap hakkında daha uzun, puan verilebilen değerlendirme. Üye başına kitap başına bir tane. |
| Alıntı | `Quote` | Kitaptan aynen aktarılan kısa bölüm. |
| Duvar | `Wall` | Bir üyenin tüm paylaşımlarının zamana göre sıralandığı profil sayfası. |
| Akış | `Feed` | Takip edilen üyelerin paylaşımları ile takip edilen kitap ve yazarlar hakkındaki paylaşımlar. |
| Okuma | `Reading` | Üyenin bir kitabı bir kez okuma süreci. Kitap yeniden okunursa yeni bir okuma açılır. |
| Okuma kaydı | `ReadingLog` | Belirli bir günde okunan sayfa sayısı. |
| Kitap kulübü | `Club` | Üyelerin birlikte kitap okuyup tartıştığı grup. |

## 4. Kapsam

Öncelikler: **Olmalı** ilk sürüm için şart. **İyi olur** süre kalırsa eklenir. **Sonra** ilk sürümden sonraya bırakılır. Web sütunu 1 Mayıs, Mobil sütunu 1 Temmuz sürümünü gösterir.

### 4.1 İşlevsel isterler

| No | İster | Öncelik | Web | Mobil |
| --- | --- | --- | --- | --- |
| **Hesap** | | | | |
| F-01 | E-posta ve şifreyle üye olma, e-postayı doğrulama | Olmalı | ✓ | ✓ |
| F-02 | Giriş, çıkış ve şifre sıfırlama | Olmalı | ✓ | ✓ |
| F-03 | Profil düzenleme: görünen ad, kullanıcı adı, kısa tanıtım, arayüz dili | Olmalı | ✓ | |
| F-04 | Hesabı ve hesaba bağlı verileri silme | Olmalı | ✓ | ✓ |
| F-05 | Google veya Apple ile giriş | Sonra | | |
| **Katalog** | | | | |
| F-10 | Kitap adı, yazar adı veya ISBN ile arama | Olmalı | ✓ | ✓ |
| F-11 | Kitap sayfası: künye, baskılar, yorumlar, incelemeler, alıntılar | Olmalı | ✓ | ✓ |
| F-12 | Yazar sayfası: kısa bilgi ve kitapları | Olmalı | ✓ | ✓ |
| F-13 | Bulunamayan kitabı elle ekleme (moderatör onayıyla) | İyi olur | ✓ | |
| F-14 | Moderatörün yinelenen eser kayıtlarını birleştirmesi | Olmalı | ✓ | |
| **Takip** | | | | |
| F-20 | Kitabı takip etme ve bırakma | Olmalı | ✓ | ✓ |
| F-21 | Yazarı takip etme ve bırakma | Olmalı | ✓ | ✓ |
| F-22 | Takip edilen üye, kitap ve yazarlara göre paylaşım akışı | Olmalı | ✓ | ✓ |
| F-23 | Başka üyeleri takip etme ve bırakma, takipçi ve takip edilen listeleri | Olmalı | ✓ | ✓ |
| **Paylaşım** | | | | |
| F-30 | Kitaba yorum ekleme | Olmalı | ✓ | |
| F-31 | Kitaba inceleme ekleme, isteğe bağlı 1-10 puan verme | Olmalı | ✓ | |
| F-32 | Kitaptan alıntı ekleme, isteğe bağlı baskı ve sayfa numarası | Olmalı | ✓ | ✓ |
| F-33 | Kendi paylaşımını düzenleme ve silme | Olmalı | ✓ | ✓ |
| F-34 | Paylaşımı "sürpriz bozan içerir" diye işaretleme | İyi olur | ✓ | |
| F-35 | Beğenme ve paylaşıma yanıt yazma | Sonra | | |
| **Duvar** | | | | |
| F-40 | Üyenin yorum, inceleme ve alıntılarını duvarında gösterme | Olmalı | ✓ | ✓ |
| F-41 | Duvarı paylaşım türüne göre süzme | İyi olur | ✓ | |
| **Okuma takibi** | | | | |
| F-70 | Kitabı "okudum", "okuyorum", "yarım bıraktım" veya "daha sonra okuyacağım" olarak işaretleme | Olmalı | ✓ | ✓ |
| F-71 | Kitaplarını duruma göre listeleme | Olmalı | ✓ | ✓ |
| F-72 | Günlük okunan sayfayı kaydetme, geçmiş bir güne kayıt ekleme ve düzeltme | Olmalı | ✓ | ✓ |
| F-73 | Günlük, haftalık, aylık ve yıllık okuma raporu | Olmalı | ✓ | ✓ |
| F-74 | Raporu önceki dönemle karşılaştırma | İyi olur | ✓ | |
| F-75 | Okuma hedefi belirleme | Sonra | | |
| **Kitap kulüpleri** | | | | |
| F-80 | Kulüp kurma: ad, açıklama, dil, açık veya onaylı katılım | Olmalı | ✓ | |
| F-81 | Kulüp arama, katılma ve ayrılma | Olmalı | ✓ | ✓ |
| F-82 | Kulübün okuduğu kitabı ve bitiş tarihini belirleme | Olmalı | ✓ | |
| F-83 | Kulüp içinde konu açma ve konulara mesaj yazma | Olmalı | ✓ | ✓ |
| F-84 | Kulüp yöneticisinin üye çıkarması ve mesaj kaldırması | Olmalı | ✓ | |
| F-85 | Kulübün okuma ilerlemesini topluca gösterme | İyi olur | ✓ | |
| F-86 | Anlık sohbet ve çevrim içi buluşma | Sonra | | |
| **Güvenli topluluk** | | | | |
| F-50 | Paylaşımı, kulüp mesajını, kulübü veya üyeyi şikâyet etme | Olmalı | ✓ | ✓ |
| F-51 | Bir üyeyi engelleme | Olmalı | ✓ | ✓ |
| F-52 | Moderatörün şikâyetleri görmesi ve içeriği kaldırması | Olmalı | ✓ | |
| F-53 | Yasaklı kelime listesiyle temel içerik süzme | Olmalı | ✓ | ✓ |
| **Dil** | | | | |
| F-60 | Arayüz dilini seçme, ilk açılışta tarayıcı veya telefon dilini kullanma | Olmalı | ✓ | ✓ |
| F-61 | Paylaşımın dilini kaydetme ve paylaşımları dile göre süzme | İyi olur | ✓ | |
| F-62 | Paylaşımları otomatik çevirme | Sonra | | |

F-04, F-50, F-51 ve F-53 sosyal özellik gibi görünmese de ilk sürümde olmalı: Apple, kullanıcı içeriği barındıran uygulamalarda [süzme, şikâyet, engelleme ve uygulama içinden hesap silme](https://developer.apple.com/app-store/review/guidelines/) istiyor.

### 4.2 İlk sürümde olmayanlar

Üyeler arası özel mesajlaşma, okuma hedefi, kişisel öneriler, kitap satışı, reklam, e-kitap okuma, anlık bildirimler.

## 5. Temel kullanıcı hikâyeleri

**H-1 Kitap bulma.** Bir ziyaretçi olarak kitabı adıyla aramak istiyorum, böylece hakkında ne yazıldığını okuyabilirim.
- "suc ve ceza" araması "Suç ve Ceza" kitabını bulur.
- "ISTANBUL" ve "istanbul" aynı sonuçları verir.
- Aynı kitabın farklı baskıları tek sonuç olarak görünür.
- Sonuç yoksa üyeye kitap ekleme yolu gösterilir (F-13 yapılırsa).

**H-2 Alıntı paylaşma.** Bir üye olarak okuduğum kitaptan alıntı paylaşmak istiyorum, böylece sevdiğim bölümler duvarımda birikir.
- Alıntı her zaman bir kitaba bağlıdır; kitap ve yazar adı otomatik gösterilir.
- Alıntı en fazla 1.000 karakterdir.
- Kaydedilen alıntı hem duvarımda hem kitap sayfasında görünür.

**H-3 İnceleme yazma.** Bir üye olarak kitabı değerlendirmek istiyorum, böylece başka okurlara yol gösteririm.
- Bir kitaba tek inceleme yazabilirim; ikinci denemede mevcut incelememi düzenlemem önerilir.
- Puan vermeden de inceleme yazabilirim.
- Kitabın ortalama puanı incelemem kaydedilince güncellenir.

**H-4 Takip.** Bir üye olarak kitap, yazar ve başka üyeleri takip etmek istiyorum, böylece ilgilendiğim yeni paylaşımları görürüm.
- Yazarı takip edince o yazarın bütün kitaplarına gelen paylaşımlar akışımda görünür.
- Üyeyi takip edince onun duvarındaki yeni paylaşımlar akışımda görünür.
- Bir paylaşım birden çok takibime uysa da akışta bir kez görünür.

**H-5 Kötüye kullanım.** Bir üye olarak uygunsuz içeriği bildirmek ve kişiyi engellemek istiyorum.
- Engellediğim kişinin paylaşımlarını hiçbir listede görmem.
- Moderatörün kaldırdığı içerik herkes için gizlenir ve kararı kimin verdiği kaydedilir.
- Birini engellediğimde iki yöndeki takip de kalkar.

**H-6 Okuma takibi.** Bir üye olarak ne okuduğumu ve ne kadar okuduğumu kaydetmek istiyorum, böylece okuma alışkanlığımı görürüm.
- Kitabı "okuyorum" yapınca başlangıç tarihi bugün olarak önerilir, değiştirebilirim.
- "Okudum" yapınca bitiş tarihi sorulur ve inceleme yazmam önerilir.
- Yarım bıraktığım kitaba sonra kaldığım yerden devam edebilirim.
- Aynı kitabı yeniden okursam önceki okumam silinmez.

**H-7 Okuma raporu.** Bir üye olarak dönemsel istatistiklerimi görmek istiyorum.
- Gün, hafta, ay veya yıl seçebilir, önceki dönemlere gidebilirim.
- Raporda okunan sayfa, biten kitap, yarım bırakılan kitap ve okuma yapılan gün sayısı bulunur.
- Günler benim saat dilimime göre hesaplanır.
- Kayıt olmayan dönemde boş grafik yerine nasıl kayıt ekleneceği gösterilir.

**H-8 Kitap kulübü.** Bir üye olarak kulüp kurup başkalarıyla aynı kitabı okumak istiyorum.
- Kurduğum kulübün yöneticisi olurum.
- Onaylı kulübe katılma isteği, yönetici kabul edince üyeliğe dönüşür.
- Onaylı kulübün tartışmalarını yalnız üyeleri görür.
- Tek yönetici, yöneticiliği devretmeden veya kulübü kapatmadan ayrılamaz.

## 6. Dil desteği

| Dil | Kod | Yayın |
| --- | --- | --- |
| Türkçe | `tr` | İlk sürüm |
| İngilizce | `en` | İlk sürüm |
| İspanyolca | `es` | Sonra |
| Fransızca | `fr` | Sonra |
| Rusça | `ru` | Sonra |
| Çince (basitleştirilmiş) | `zh-Hans` | Sonra |

**Altyapı ilk günden kurulur, çeviriler aşamalı eklenir.** Metinleri sonradan koddan ayıklamak pahalıdır, yeni bir dil dosyası eklemek ucuzdur. İlk sürümü iki dille çıkarmak, yapının gerçekten çalıştığını da kanıtlar.

- Koda gömülü arayüz metni olmaz; tüm metinler dil dosyalarından gelir.
- Tarih, sayı ve çoğul biçimleri dile göre gösterilir. Rusçanın birden çok çoğul biçimi vardır.
- E-postalar da üyenin dilinde gönderilir.
- Kullanıcıların yazdığı içerik çevrilmez, yazıldığı dilde kalır.
- Kitap adı, varsa üyenin dilindeki baskının adıyla gösterilir; yoksa özgün adıyla.
- Yeni bir dil, metinleri o dili iyi bilen biri gözden geçirmeden yayına alınmaz.

## 7. İşlevsel olmayan isterler

| No | Konu | İster |
| --- | --- | --- |
| N-01 | Hız | Arama ve sayfa verisi isteklerinin %95'i sunucuda 500 ms altında yanıtlanır (100.000 eserlik veriyle). |
| N-02 | Güvenlik | Şifreler özetlenerek saklanır, trafik HTTPS'tir, giriş denemeleri sınırlandırılır. |
| N-03 | Kişisel veri | Yalnız gerekli veri toplanır; aydınlatma metni, veri silme ve verinin tutulduğu ülkenin kaydı bulunur. |
| N-04 | Erişilebilirlik | Web arayüzü WCAG 2.2 AA düzeyini hedefler. |
| N-05 | Uyumluluk | Güncel Chrome, Edge, Firefox ve Safari; telefon ekranında da kullanılabilir web. |
| N-06 | Kalite | Her değişiklik otomatik testlerden geçmeden ana dala alınmaz. |
| N-07 | İzlenebilirlik | Sunucu hataları kayda alınır; kayıtlarda şifre veya e-posta bulunmaz. |
| N-08 | Yedekleme | Veritabanı günlük yedeklenir, geri yükleme yayından önce en az bir kez denenir. |

## 8. Hukuki konular

Bu bölüm hukuki görüş değildir. Gerçek kullanıcılara açmadan önce bir uzmana danışılmalı.

- **Telif (alıntılar):** Alıntı kısa tutulur (1.000 karakter sınırı bizim seçimimizdir, yasal bir eşik değildir), eser ve yazar adı her zaman gösterilir. Hak sahibinin kaldırma isteği için iletişim yolu bulunur. 5846 sayılı Kanun'un 35. maddesi ve hedef ülkelerdeki karşılıkları incelenecek.
- **Kişisel veri:** Türkiye'de KVKK, Avrupa'daki kullanıcılar için GDPR geçerli olabilir. Sunucu yurt dışındaysa [yurt dışına aktarım kuralları](https://www.kvkk.gov.tr/Icerik/2053/Yurtdisina-Aktarim) ayrıca incelenecek.
- **Çin:** Çince arayüz sunmak ile Çin'de hizmet vermek ayrı konulardır. İlk hedef, Çin dışındaki Çince okurlarıdır.

## 9. Riskler

| Risk | Etki | Önlem |
| --- | --- | --- |
| Kitap verisinde yinelenen kayıtlar yorumları farklı sayfalara bölebilir ([test sonucu](02-yazilim-tasarimi.md#41-arama-ve-kitap-verisi)) | Yüksek | Birleştirme adaylarını işaretleme, moderatör onayı (F-14) |
| Az bilinen veya yeni Türkçe kitaplar kaynakta bulunmayabilir | Orta | Elle ekleme (F-13) |
| Kulüpler, okuma takibi ve raporlar web takvimini zorlayabilir | Yüksek | Kulüpler en son yapılır. 15 Nisan'da temel kulüp akışı çalışmıyorsa kulüpler web yayınından sonraya kayar, 1 Mayıs korunur |
| Frontend öğrenme süresi takvimi uzatabilir | Yüksek | Önce web, mobil iki ay sonra |
| Mobil mağaza süreci uzayabilir | Orta | Yeni kişisel Google Play hesapları [en az 12 kişiyle 14 gün kapalı test](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) yapmak zorunda; 1 Temmuz için test en geç Haziran başında başlamalı |
| Kapsam büyüyebilir | Orta | Yeni fikirler önce "Sonra" listesine girer |

## 10. Kararlar ve varsayımlar

Cihat'ın 24 Aralık 2026 tarihli kararları:

1. Üyeler birbirini takip edebilir ve kitap kulüpleri kurabilir.
2. Okuma durumları ile günlük, haftalık, aylık ve yıllık raporlar bulunur.
3. Puanlama 1-10'dur.
4. Mobil uygulama 1 Temmuz 2027'de hazır olur.

Bu kararları uygularken kullanılan varsayımlar:

1. **Günlük rapor için sayfa kaydı gerekir.** Yalnız "okuyorum" ve "okudum" bilgisiyle günlük okuma hesaplanamaz, bu yüzden üye okuduğu sayfayı girer (F-72). Sayfa girmeyen üyede rapor yalnız kitap sayılarını gösterir.
2. **Okuma listeleri herkese açık, raporlar yalnız üyenin kendisine görünür.**
3. **Kulüplerde etkileşim konu ve mesaj biçimindedir**, anlık sohbet değildir.

## 11. Farklılaşma fikirleri

İlk sürüm sonrası için başlangıç listesi. Bunlar öneridir; örnek uygulamalarda bulunup bulunmadıkları ayrıca araştırılmalı.

- **Diller arası alıntı eşleştirme:** Aynı alıntıyı farklı dillerdeki baskılarından yan yana gösterme. Altı dil desteğiyle doğal olarak birleşir.
- **Fotoğraftan alıntı:** Sayfanın fotoğrafını çekip metni otomatik alma.
- **Sayfa duyarlı yorumlar:** Üyenin henüz gelmediği bölümlere ait yorumları gizleme.
- **Alıntı haritası:** Bir temaya göre farklı kitaplardaki alıntılar arasında gezinme.
