using MySqlConnector;
using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

public class AntrenorDAL : IVeriErisim<Antrenor>
{
    public void Ekle(Antrenor nesne)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            @"INSERT INTO antrenorler (ad_soyad, uzmanlik_bransi, aktif_mi)
              VALUES (@ad_soyad, @uzmanlik_bransi, @aktif_mi);", conn);
        cmd.Parameters.AddWithValue("@ad_soyad", nesne.AdSoyad);
        cmd.Parameters.AddWithValue("@uzmanlik_bransi", nesne.UzmanlikBransi);
        cmd.Parameters.AddWithValue("@aktif_mi", nesne.AktifMi ? 1 : 0);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    private const string Secim = "SELECT id, ad_soyad, uzmanlik_bransi, aktif_mi FROM antrenorler";

    public List<Antrenor> Listele()
    {
        var liste = new List<Antrenor>();
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(Secim + " ORDER BY id DESC", conn);
        conn.Open();
        using var dr = cmd.ExecuteReader();
        while (dr.Read()) liste.Add(Oku(dr));
        return liste;
    }

    public Antrenor? IdIleGetir(int id)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(Secim + " WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? Oku(dr) : null;
    }

    private static Antrenor Oku(MySqlDataReader dr) => new()
    {
        Id = dr.GetInt32("id"),
        AdSoyad = dr.GetString("ad_soyad"),
        UzmanlikBransi = dr.GetString("uzmanlik_bransi"),
        AktifMi = dr.GetBoolean("aktif_mi")
    };

    public void Guncelle(Antrenor nesne)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            @"UPDATE antrenorler
              SET ad_soyad = @ad_soyad, uzmanlik_bransi = @uzmanlik_bransi, aktif_mi = @aktif_mi
              WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", nesne.Id);
        cmd.Parameters.AddWithValue("@ad_soyad", nesne.AdSoyad);
        cmd.Parameters.AddWithValue("@uzmanlik_bransi", nesne.UzmanlikBransi);
        cmd.Parameters.AddWithValue("@aktif_mi", nesne.AktifMi ? 1 : 0);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void PasifeAl(int id)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            "UPDATE antrenorler SET aktif_mi = 0 WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}