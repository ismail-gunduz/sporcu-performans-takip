using MySqlConnector;
using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

public class SporcuDAL : ISporcuDAL
{
    private const string Secim = "SELECT id, ad_soyad, dogum_tarihi, brans, boy_cm, kilo_kg, durum FROM sporcular";

    public List<Sporcu> Listele()
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();
        using var komut = new MySqlCommand(Secim + " ORDER BY ad_soyad, id", db);
        using var okur = komut.ExecuteReader();
        var liste = new List<Sporcu>();
        while (okur.Read()) liste.Add(Oku(okur));
        return liste;
    }

    public Sporcu? IdIleGetir(int id)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();
        using var komut = new MySqlCommand(Secim + " WHERE id = @id", db);
        komut.Parameters.AddWithValue("@id", id);
        using var okur = komut.ExecuteReader();
        return okur.Read() ? Oku(okur) : null;
    }

    private static Sporcu Oku(MySqlDataReader okur) => new Sporcu
    {
        Id = okur.GetInt32("id"),
        AdSoyad = okur.GetString("ad_soyad"),
        DogumTarihi = okur.GetDateTime("dogum_tarihi"),
        Brans = okur.GetString("brans"),
        BoyCm = okur.GetDecimal("boy_cm"),
        KiloKg = okur.GetDecimal("kilo_kg"),
        Durum = okur.GetString("durum")
    };

    public void Ekle(Sporcu nesne)
    {
        const string sql = @"INSERT INTO sporcular (ad_soyad, dogum_tarihi, brans, boy_cm, kilo_kg, durum)
                             VALUES (@ad, @dogum, @brans, @boy, @kilo, @durum)";
        using var db = DbHelper.BaglantiOlustur();
        db.Open();
        using var komut = new MySqlCommand(sql, db);
        ParametreleriEkle(komut, nesne);
        komut.ExecuteNonQuery();
        nesne.Id = checked((int)komut.LastInsertedId);
    }

    public void Guncelle(Sporcu nesne)
    {
        const string sql = @"UPDATE sporcular SET ad_soyad=@ad, dogum_tarihi=@dogum, brans=@brans,
                             boy_cm=@boy, kilo_kg=@kilo, durum=@durum WHERE id=@id";
        using var db = DbHelper.BaglantiOlustur();
        db.Open();
        using var komut = new MySqlCommand(sql, db);
        ParametreleriEkle(komut, nesne);
        komut.Parameters.AddWithValue("@id", nesne.Id);
        if (komut.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Sporcu bulunamadı. Listeyi yenile.");
    }

    private static void ParametreleriEkle(MySqlCommand komut, Sporcu sporcu)
    {
        komut.Parameters.AddWithValue("@ad", sporcu.AdSoyad);
        komut.Parameters.AddWithValue("@dogum", sporcu.DogumTarihi.Date);
        komut.Parameters.AddWithValue("@brans", sporcu.Brans);
        komut.Parameters.AddWithValue("@boy", sporcu.BoyCm);
        komut.Parameters.AddWithValue("@kilo", sporcu.KiloKg);
        komut.Parameters.AddWithValue("@durum", sporcu.Durum);
    }

    public void PasifeAl(int id)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();
        using var komut = new MySqlCommand("UPDATE sporcular SET durum='Pasif' WHERE id=@id", db);
        komut.Parameters.AddWithValue("@id", id);
        if (komut.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Sporcu bulunamadı. Listeyi yenile.");
    }
}
