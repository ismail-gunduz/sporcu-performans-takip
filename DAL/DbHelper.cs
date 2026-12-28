using System.Text.Json;
using MySqlConnector;

namespace SporcuTakip.DAL;

public static class DbHelper
{
    // Formdan girilen ayarlar yalnızca başarılı bir kontrolden sonra oturuma alınır.
    private static string? oturum;
    public static bool OturumAcik => oturum != null;

    // Visual Studio ile çalışırken ayar dosyası .csproj yanında kalır.
    // Kurulu sürümde uygulama klasöründen okunur.
    private static string AyarYolu()
    {
        string klasor = AppContext.BaseDirectory;
        string kok = Path.GetFullPath(Path.Combine(klasor, "..", "..", ".."));
        if (File.Exists(Path.Combine(kok, "SporcuTakip.csproj")))
            klasor = kok;
        return Path.Combine(klasor, "dbconfig.json");
    }

    // Bağlantıyı açma ve using ile kapatma sorumluluğu çağıran DAL sınıfındadır.
    public static MySqlConnection BaglantiOlustur()
    {
        if (oturum != null) return new MySqlConnection(oturum);
        return new MySqlConnection(BaglantiMetni(DosyadanOku()));
    }

    public static bool DosyaVar => File.Exists(AyarYolu());

    private static Dictionary<string, string> DosyadanOku()
    {
        string yol = AyarYolu();
        if (!File.Exists(yol))
            throw new InvalidOperationException(
                "dbconfig.json bulunamadı. Proje klasöründe dbconfig.example.json dosyasını kopyalayıp doldur.");

        Dictionary<string, string>? ayarlar;
        try
        {
            ayarlar = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(yol));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("dbconfig.json okunamadı. Dosyayı ve tırnak işaretlerini kontrol et.");
        }

        return ayarlar ?? throw new InvalidOperationException("dbconfig.json boş.");
    }

    private static string BaglantiMetni(Dictionary<string, string> ayarlar)
    {
        string Oku(string alan, string baslik)
        {
            if (!ayarlar.TryGetValue(alan, out var deger) || string.IsNullOrWhiteSpace(deger))
                throw new InvalidOperationException($"{baslik} alanını doldur.");
            return deger;
        }

        string sunucu = Oku("Server", "MySQL sunucusu").Trim();
        if (sunucu.Contains(',') || sunucu.Contains(';') || sunucu.Contains('/') || sunucu.Contains('\\'))
            throw new InvalidOperationException("Sunucu alanına okulun MySQL sunucu adını veya IP adresini yaz.");
        if (!ushort.TryParse(Oku("Port", "Port"), out var port) || port == 0)
            throw new InvalidOperationException("Port alanını okulun verdiği sayı ile doldur.");

        var ayar = new MySqlConnectionStringBuilder
        {
            Server = sunucu, Port = port, Database = Oku("Database", "Veritabanı adı").Trim(),
            UserID = Oku("UserID", "Kullanıcı adı").Trim(), Password = Oku("Password", "Parola"),
            ConnectionTimeout = 6, DefaultCommandTimeout = 10,
            SslMode = MySqlSslMode.Required
        };
        return ayar.ConnectionString;
    }

    // Seçili veritabanında yalnızca okuma yapar. Bir tablo eksikse sorgu hata verir.
    public static async Task<(long Sporcu, long Toplam)> SinaAsync(
        Dictionary<string, string>? yeniAyarlar = null, CancellationToken iptal = default)
    {
        string metin = yeniAyarlar != null
            ? BaglantiMetni(yeniAyarlar)
            : oturum ?? BaglantiMetni(DosyadanOku());

        const string sql = @"SELECT
            (SELECT COUNT(*) FROM sporcular),
            (SELECT COUNT(*) FROM antrenorler),
            (SELECT COUNT(*) FROM antrenman_programlari),
            (SELECT COUNT(*) FROM antrenman_oturumlari),
            (SELECT COUNT(*) FROM performans_olcumleri)";

        using var db = new MySqlConnection(metin);
        await db.OpenAsync(iptal);
        using var komut = new MySqlCommand(sql, db);
        using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            throw new InvalidOperationException("Tablo sayıları okunamadı.");

        long sporcu = okuyucu.GetInt64(0);
        long toplam = sporcu;
        for (int i = 1; i < okuyucu.FieldCount; i++)
            toplam += okuyucu.GetInt64(i);
        iptal.ThrowIfCancellationRequested();
        oturum = metin;
        return (sporcu, toplam);
    }
}
