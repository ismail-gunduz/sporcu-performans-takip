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

    public List<Antrenor> Listele()
    {
        var liste = new List<Antrenor>();
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            "SELECT id, ad_soyad, uzmanlik_bransi, aktif_mi FROM antrenorler ORDER BY id DESC;", conn);
        conn.Open();
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new Antrenor
            {
                Id = dr.GetInt32("id"),
                AdSoyad = dr.GetString("ad_soyad"),
                UzmanlikBransi = dr.GetString("uzmanlik_bransi"),
                AktifMi = dr.GetInt32("aktif_mi") == 1
            });
        }
        return liste;
    }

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