# Sporcu Antrenman ve Performans Takip Sistemi

Antrenörlerin sporcuları, programları, oturumları ve ölçümleri takip etmesi için C# Windows Forms başlangıç projesi. Ekip üyeleri İsmail, Gül, Simge ve Ela. [GitHub deposu](https://github.com/ismail-gunduz/sporcu-performans-takip) · [Ekip görevleri ve beş günlük plan](docs/Ekip.md) · [Mimari ve doğrulama](docs/Mimari.md)

## Mevcut kapsam

Ana menü, sporcu işlemleri, MySQL erişim kodu, beş tablo ve örnek veriler hazır. Antrenör, planlama ve performans ekranları tasarıma açık başlangıç formlarıdır. Bu sürüm ilk ekip çalışması içindir. İlk kurulumda MySQL 8.0.46 üzerinde phpMyAdmin ile beş tablo, altı yabancı anahtar ve 13 kurgu kayıt doğrulandı. WinForms üzerinden canlı bağlantı ve ekip entegrasyonu ayrıca denenmeli. Projects bağlantısını doğruladıktan sonra ekleyin.

## Önce örneklerle aç

1. Depoyu klonla veya kaynak ZIP dosyasını kısa bir klasör yoluna çıkar. Windows'ta Visual Studio 2022, .NET masaüstü geliştirme bileşeni ve .NET 8 hedefleme paketi gerekir. Proje `net8.0-windows` ve NuGet üzerinden `MySqlConnector 2.6.1` kullanıyor. Bu bilgisayarda .NET SDK 9.0.321 ile derlendi.
2. `SporcuTakip.sln` dosyasını aç. NuGet geri yüklemesi bitince **F5 → Örneklerle dene**. İlk indirmede paketler önbellekte yoksa internet gerekir. Komut satırı alternatifi proje klasöründe `dotnet run --project SporcuTakip.csproj`.
3. **Yeni kayıt** ile kurgu bir ad, işaret kutusu seçili bir doğum tarihi, branş, boy ve kilo gir. Kaydet. İsim veya branşla ara. Satıra tıklayıp durumu değiştir ve **Güncelle**. Yeni kişi için önce **Yeni kayıt** kullan.
4. Örnek modu yalnızca sporcu formu içindir. Kayıtlar ana menü kapandığında silinir. Okul sunucusuna aktarılmaz. Gerçek mod ayrı **Sporcular** düğmesidir.
5. Tasarım için Çözüm Gezgini'nde `UI/SporcuForm.cs` üzerine sağ tıkla, **Tasarımcıyı Görüntüle** seçeneğini kullan. Kısayol **Shift+F7**. Kod için **F7**. Form yerleşimi `.Designer.cs` içinde, olaylar formun kendi `.cs` dosyasındadır. Tablo sütunları ile durum seçenekleri form açıldığında doldurulur. Bunları Toolbox'tan tekrar ekleme.

## Okul veritabanı

Ekip aynı kaynak kodunu ve tablo yapısını kullanır. Her üye kendi hesabına ayrılan veritabanında çalışır. Birinin yaptığı veri değişikliği diğerinin veritabanına yansımaz.

1. Kampüs dışındaysan okul VPN'ine bağlan. Visual Studio'da çözümü açıp F5 tuşuna bas.
2. **Tabloların zaten kuruluysa** doğrudan 3. adıma geç. Yalnızca ilk kurulumda, kendi boş proje veritabanını phpMyAdmin üzerinden seç. **İçe aktar** ile önce `database/schema.sql`, ardından bir kez `database/sample_data.sql` çalıştır. Tablo görüyorsan betikleri tekrarlama. Örnekler tekrar eklenebilir.
3. Ana menüde **Bağlantıyı sına** düğmesini seç. Okulun rehberinde MySQL için verilen sunucuyu ve portu ayrı alanlara yaz. phpMyAdmin'in tarayıcı adresini kullanma. Kendi kullanıcı adını gir, önerilen veritabanı adını kontrol et. Parolanı sadece bilgisayarındaki pencerede gir.
4. Pencerede **Bağlantıyı sına** düğmesine bas. Beş tabloyu tek bir SELECT sorgusuyla kontrol eder. İlk örnek veriler değişmediyse ana menüde 4 sporcu ve toplam 13 kayıt görünür. **Sporcular** ile MySQL listesini aç. **Örneklerle dene** bellekteki bağımsız listeyi gösterir.
5. Formdaki bilgiler dosyaya yazılmaz. Uygulamayı kapatınca yeniden bağlanman gerekir. Bu sürüm MySQL için TLS ister. Hata alırsan doğru port ile VPN'i kontrol et. Sunucu TLS kabul etmiyorsa ders sorumlusundan bağlantı ayarlarını doğrula. Bilgilerin gözüktüğü ekran görüntüsünü paylaşma.
6. Alternatif olarak, mevcut bir yerel `dbconfig.json` kullanıyorsan bağlantı penceresindeki **Dosyadan sına** düğmesiyle okuyabilirsin. Biçim için `dbconfig.example.json` örneğini incele. Gerçek ayar dosyası Git'e ve paylaşım paketine girmemelidir. Başarılı ilk bağlantıdan sonra **Tekrar sına** etkin oturumu kontrol eder.

### Canlı kontrol

Kendi test veritabanında yeni bir kurgu sporcu ekle, uygulamayı tamamen kapat. Yeniden bağlanınca **Sporcular** bölümünde adıyla ara. Kayıt kalıcı olmalı. Ardından negatif boyla kayıt dene. Uyarı verilmeli ve kayıt sayısı değişmemeli. Sonuçları kendi Issue ve PR açıklamana yaz.

## Ekip çalışması

1. Depoyu klonla ve güncel `main` dalından kendi görevine ait dalı oluştur. Görevin kapsamını, sorumlusunu ve kabul ölçütlerini bir Issue ile kaydet.
2. [Ekip planındaki](docs/Ekip.md) modülüne ait dosyalarda çalış. Ortak sınıfları ve tablo adlarını değiştirmeden önce ekiple konuş.
3. Uygulamayı derle ve ilgili kontrolleri çalıştır. Commit öncesi eklediğin dosyaları incele. Bağlantı bilgilerini, gerçek kişi verilerini ve kişisel ayar dosyalarını paylaşma.
4. Pull request açıklamasına ilgili Issue numarasını, denenen adımları, sonuçları ve açık eksikleri yaz. Başka bir ekip üyesinin incelemesinden sonra değişiklikleri birleştir.

## Kullanılan kaynaklar

- IYZ2209 dönem projesi yönergesi ve ekibin v4 proje rehberi.
- [Microsoft Windows Forms denetimleri](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-add-to-a-form), [phpMyAdmin](https://docs.phpmyadmin.net/en/latest/intro.html) ve [MySqlConnector](https://mysqlconnector.net/tutorials/basic-api/).
- Yapay zekâ desteği bu başlangıç paketinde mimari, C# sınıfları, form tasarımı, SQL taslağı, örnekler, belge ve yerel kontroller için kullanıldı. Her üye incelediği, yazdığı, değiştirdiği ve doğruladığı bölümleri kendi katkısıyla uyumlu biçimde kaydetmeli. Sonraki destekleri ayrıca belirtin.
