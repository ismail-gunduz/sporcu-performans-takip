# Sporcu kaydı nasıl ilerliyor?

1. **UI/SporcuForm.cs** içinde `btnKaydet_Click` girişleri okur, sayıları dönüştürür ve bir `Sporcu` oluşturur. Boy veya kilo geçersizse ilgili özellik değer atamasını reddeder.
2. **BLL/SporcuService.cs** içinde `Ekle` veya `Guncelle`, ortak `Dogrula` metodunu çağırır. Zorunlu alanlar, doğum tarihi, durum ve ondalık basamaklar denetlenir.
3. **UI/BaglantiForm.cs** ile girilen bilgiler BaglantiService üzerinden DbHelper sınıfına gider. Beş tablonun kayıt sayıları tek SELECT ile okunur. Başarılı olursa bağlantı ayarı o uygulama oturumu için bellekte tutulur. **DAL/SporcuDAL.cs** parametreli sorguyu hazırlar. `DbHelper` yerel ayarlarla bir bağlantı nesnesi oluşturur. DAL açar ve `using` blok sonunda bağlantıyı kapatır.
4. Kayıt sonrası liste yeniden okunur. Arama ve filtreleme ekrandaki kopyada yapılır. Başka bir kullanıcı değişiklik yaptıysa **Yenile** ile güncel listeyi al. Oturum kaydında servis ayrıca seçilen kimliği sorgulamalı.
5. **Örneklerle dene** seçeneği `OrnekSporcuDAL` kullanır. Aynı servisi çalıştırır, SQL çalıştırmaz. Bağlantı koparsa gerçek mod kendiliğinden örnek moda geçmez.

## Sınıf ilişkileri

Aşağıdaki kesintisiz ilişkiler başlangıç paketinin sporcu bölümünü gösterir. Antrenor, KardiyoAntrenmani ve KuvvetAntrenmani ileride eklenecektir.

```mermaid
classDiagram
    Kisi <|-- Sporcu
    IVeriErisim~Sporcu~ <|-- ISporcuDAL
    ISporcuDAL <|.. SporcuDAL
    ISporcuDAL <|.. OrnekSporcuDAL
    SporcuForm --> SporcuService
    SporcuService --> ISporcuDAL
    SporcuService --> Sporcu
    SporcuDAL --> DbHelper
```

Kalıtım örneği olarak `Id` ve `AdSoyad` özelliklerini Sporcu ve gelecekte Antrenor, Kisi sınıfından alır. Kapsülleme örneği olarak Sporcu sınıfındaki BoyCm ve KiloKg negatif değeri reddeder. Arayüz sayesinde servis örnek kayıtlarla ve MySQL ile aynı metotları çağırır. Soyut Antrenman sınıfı gelecekte iki farklı puan hesabı için ortak `EforPuaniHesapla()` imzasını tanımlar.

## Veritabanı ilişkileri

```mermaid
erDiagram
    sporcular ||--o{ antrenman_programlari : alir
    antrenorler ||--o{ antrenman_programlari : hazirlar
    sporcular ||--o{ antrenman_oturumlari : katilir
    antrenorler ||--o{ antrenman_oturumlari : yonetir
    antrenman_programlari o|--o{ antrenman_oturumlari : kapsar
    antrenman_oturumlari ||--o| performans_olcumleri : icerir
```

Tüm birincil anahtarlar `id INT AUTO_INCREMENT`. Oturumda `program_id` boş bırakılabilir. Ölçümde `oturum_id` zorunlu, yabancı anahtar ve benzersizdir. Böylece bir oturuma en çok bir ölçüm bağlanır. Oturumun tamamlandığını Ela'nın servisi ayrıca doğrulamalı. SQL alanlarının tam listesi `database/schema.sql` içindedir.

## Başlangıç kontrolleri

| Deneme | Beklenen sonuç | Bu pakette doğrulanan |
|---|---|---|
| T01. Doğum tarihini seç, geçerli boy ve kiloyla kurgu bir sporcu ekle, adıyla ara | Bir eşleşme ve doğru değerler | Örnek modunda form ve servis kontrolü geçti |
| T02. Geçerli diğer alanlarla boyu -3 gir ve kaydet | Boy uyarısı, değişmeyen kayıt sayısı | Örnek modunda form ve model kontrolü geçti |
| Bir sporcuyu Sakat yap, ardından Pasif yap ve branşla filtrele | Kayıt silinmeden durumu değişir | Bellek içi servis kontrolü geçti |
| Bağlantı penceresinde geçersiz port veya boş parola dene | Bağlantı kurulmaz, dosya yazılmaz | Yerel kontrol geçti |
| phpMyAdmin üzerinden boş veritabanına bir kez kurulum | 5 tablo, 6 yabancı anahtar, aynı oturuma tek ölçüm | İlk kurulumda yapı ve 13 örnek kayıt doğrulandı |
| WinForms ile okul veritabanına ilk bağlantı | Başlangıç verisi değişmediyse 4 sporcu, toplam 13 kayıt | Kendi hesabınla doğrula |
| T01 ve T02'yi MySQL ile tekrarla, programı yeniden aç | Başarılı kayıt korunur, hatalı kayıt oluşmaz | Okul sunucusunda denenmeli |
| T14. İki formda aynı tamamlanmış oturuma ölçüm ekle | Tek kayıt, ikinci istekte uyarı | Ela ile entegrasyondan sonra denenmeli |

Bu tablo ekip test raporunun başlangıcıdır. Sonuçlara gerçek Issue/PR bağlantılarını ve işlemi yapan kişiyi ekleyin. Ekip bölümleri tamamlanınca sınıf şemasını da güncelleyin.
