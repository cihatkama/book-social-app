# 002: Mikroservis yerine modüler monolit

**Bağlam:** Tek geliştirici, yaklaşık 18 hafta, henüz bilinmeyen kullanıcı sayısı.

**Karar:** Tek uygulama ve tek veritabanı; içeride `Identity`, `Catalog`, `Community`, `Moderation` modülleri.

**Gerekçe:** Mikroservisler ağ hataları, dağıtık veri ve çoklu yayın gibi sorunlar ekler, bu ölçekte karşılığını vermez. Net modül sınırları düzeni korur ve gerekirse bir modülü sonra ayırmaya izin verir.

**Sonuç:** Modüller birlikte yayımlanır ve ölçeklenir. Sınırların zamanla bozulmaması için mimari testler gerekir.
