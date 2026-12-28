# Ekip çalışma planı

## İlk paylaşım

İsmail, dört kişiyi ve öğretim üyesini depo ile Projects panosunda kontrol eder. Herkes aynı çözümden dal açar. Ekipte başka proje oluşturan olmasın. Gül ve Ela ortak sınıflardan başlayabilir. Simge diğer servisler hazır olana kadar oturum modelini, saat kesişim testlerini ve formu geliştirebilir.

Her üye kendi veritabanını kullanır. Kurulum yalnızca boş bir veritabanında bir kez yapılır. Ortak sınıfları ve tablo adlarını değiştirirken diğer modüllerin bağımlılıklarını kontrol edin. Kişisel bağlantı dosyalarını ve hesap bilgilerini paylaşmayın.

## Beş günlük öneri

| Gün | İsmail | Gül | Simge | Ela |
|---|---|---|---|---|
| 1 | Ortak altyapıyı incele, paylaş, okul bağlantısını doğrula | Antrenör ve program modelleri, form | Oturum modeli, form, saat kontrolü | İki antrenman sınıfı ve hesaplama örnekleri |
| 2 | Boş MySQL veritabanında kurulum ve kalıcılık | Antrenör ve program DAL, servisler | Oturum DAL, tarih ve saat çakışmaları | Ölçüm modeli, DAL ve alan doğrulamaları |
| 3 | PR inceleme ve bütünleştirme | Pasif antrenör kuralı | Güncel sporcu, antrenör, program denetimleri ve durum geçişleri | Tamamlanan oturumdan ölçüm ekleme ve düzeltme |
| 4 | T01, T02, Ela ile T14, şemaları güncelle | T03, T04, T09 | T05, T06, T09–T12, T16 | T07, T08, T13–T16, rapor |
| 5 | Temiz kurulum, README, erişim, teslim etiketi | Sunum ve hata provası | Sunum ve hata provası | Test sonuçlarını birleştir, sunum provası |

Dört gün kaldıysa 3. günün sonunda ortak denemeye başlayın. 4. günü temiz kurulum, kritik hatalar ve sunuma ayırın. Teslim saatini ders duyurusundan doğrulayın.

## Ortak kurallar

- Proje ve kök ad alanı `SporcuTakip`. Alt ad alanları `Entities`, `DAL`, `BLL`, `UI`. Sınıf adları ASCII. Formlar servisi, servisler DAL'ı çağırır. Form olaylarına SQL yazılmaz. Entity Framework kullanılmaz.
- `IVeriErisim<T>` üç işlem içerir. `void Ekle(T nesne)`, `List<T> Listele()`, `void Guncelle(T nesne)`. Özel metotlar ilgili DAL'a eklenir. `using var db = DbHelper.BaglantiOlustur();` sonrasında `db.Open();` çağırın. Her SQL girdisini parametreyle bağlayın.
- Mevcut `new SporcuService().Listele()` tüm sporcuları getirir. `new SporcuService().IdIleGetir(id)` bulunamazsa null döner. Kayıt anında tekrar okunur. `Durum` değeri Aktif, Sakat veya Pasif.
- **Gül ile Simge için önerilen sözleşme** — `AntrenorService.IdIleGetir(int id)` ve `AntrenmanProgramiService.IdIleGetir(int id)`. İlgili model ya da null döndürür. Liste için `Listele()`. İkisinde de `AktifMi` bool, programda `SporcuId` ve `AntrenorId` int.
- **Simge ile Ela için önerilen sözleşme** — `AntrenmanOturumuService.IdIleGetir(int id)`. Sonuç oturum ya da null. `ProgramId` int?, `Tur` ve `Durum` string. Saatler TimeSpan. Bu ve önceki satırdaki servisler henüz yazılmadı. Adları ekipçe kesinleştirin.

## İlk modül kontrolleri

- **Gül** antrenör ekleme ve listelemeyi doğrular. Pasif antrenöre program atama girişimi reddedilmelidir.
- **Simge** sporcu veya antrenör için çakışan saatleri ve birbirini takip eden oturumları kontrol eder. Yalnızca planlanmış oturumlar değiştirilebilir.
- **Ela** 5 km ve 20 dakika için 15,00, 5 km ve 40 dakika için 7,50, 3 set × 10 tekrar × 50 kg için 15,00 puan hesaplandığını kontrol eder. Bir oturuma ikinci bir ölçüm eklenemez.

## İsmail'in ilk Issue'ları

| Gün | İş | Kabul ölçütü |
|---|---|---|
| 1 | Ortak Windows Forms çözümünü ve ortak sınıfları hazırla | Temiz kopya derlenir, ana menüden dört form açılır. Ekip sınıf ve metot adlarını bilir. |
| 1–2 | MySQL şemasını, örnek verileri ve bağlantıyı doğrula | Boş veritabanında beş tablo kurulur. Aynı oturuma ikinci ölçüm engellenir. Yerel ayarlar Git'te görünmez. |
| 2 | Sporcu işlemlerini doğrula | T01 ve T02 geçer. Güncelleme ve pasife alma sonrası veri yeniden açılışta kalır. |
| 3–5 | Modülleri birleştir ve belgeyi güncelle | Üye PR'ları incelenir, örnek senaryolar denenir, ayrı temiz kurulum başarılıdır. |

Her görev için sorumlu, hedef gün, açıklama ve kabul ölçütü yazın. Yapılacak → Devam ediyor → Kontrolde → Tamamlandı. PR açıklamasına gerçek Issue numarasını, yapılanı, test sonucunu ve katkıları ekleyin. Haftalık İlerleme kaydını da güncelleyin.
