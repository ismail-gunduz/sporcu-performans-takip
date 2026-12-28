using MySqlConnector;

namespace SporcuTakip.UI;

internal static class HataMesaji
{
    // Ham bağlantı hatası kullanıcı veya sunucu ayrıntıları içerebilir.
    public static string Acikla(Exception hata) => hata switch
    {
        MySqlException { Number: 1142 } => "Hesabın bu tabloyu okumaya yetkili değil. Kendi veritabanını seç.",
        MySqlException { Number: 1045 } => "MySQL kullanıcı adını ve parolanı kontrol et.",
        MySqlException { Number: 1044 or 1049 } => "Veritabanı adını ve erişim iznini kontrol et.",
        MySqlException { Number: 1146 } => "Tablo bulunamadı. Seçili veritabanını ve schema.sql kurulumunu kontrol et.",
        MySqlException e => $"MySQL hatası ({e.Number}). VPN, sunucu, port ve TLS ayarlarını kontrol et.",
        ArgumentException or InvalidOperationException => hata.Message,
        _ => "İşlem tamamlanamadı. Bağlantı ve alan değerlerini kontrol et."
    };
}
