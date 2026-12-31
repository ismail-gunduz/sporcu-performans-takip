using MySqlConnector;
using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

public class AntrenmanProgramiDAL : IVeriErisim<AntrenmanProgrami>
{
    public void Ekle(AntrenmanProgrami nesne)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            @"INSERT INTO antrenman_programlari (program_adi, hedef, sporcu_id, antrenor_id, aktif_mi)
              VALUES (@program_adi, @hedef, @sporcu_id, @antrenor_id, @aktif_mi);", conn);
        cmd.Parameters.AddWithValue("@program_adi", nesne.ProgramAdi);
        cmd.Parameters.AddWithValue("@hedef", nesne.Hedef);
        cmd.Parameters.AddWithValue("@sporcu_id", nesne.SporcuId);
        cmd.Parameters.AddWithValue("@antrenor_id", nesne.AntrenorId);
        cmd.Parameters.AddWithValue("@aktif_mi", nesne.AktifMi ? 1 : 0);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<AntrenmanProgrami> Listele()
    {
        var liste = new List<AntrenmanProgrami>();
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            @"SELECT id, program_adi, hedef, sporcu_id, antrenor_id, aktif_mi
              FROM antrenman_programlari ORDER BY id DESC;", conn);
        conn.Open();
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            liste.Add(new AntrenmanProgrami
            {
                Id = dr.GetInt32("id"),
                ProgramAdi = dr.GetString("program_adi"),
                Hedef = dr.GetString("hedef"),
                SporcuId = dr.GetInt32("sporcu_id"),
                AntrenorId = dr.GetInt32("antrenor_id"),
                AktifMi = dr.GetInt32("aktif_mi") == 1
            });
        }
        return liste;
    }

    public void Guncelle(AntrenmanProgrami nesne)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            @"UPDATE antrenman_programlari
              SET program_adi = @program_adi, hedef = @hedef,
                  sporcu_id = @sporcu_id, antrenor_id = @antrenor_id, aktif_mi = @aktif_mi
              WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", nesne.Id);
        cmd.Parameters.AddWithValue("@program_adi", nesne.ProgramAdi);
        cmd.Parameters.AddWithValue("@hedef", nesne.Hedef);
        cmd.Parameters.AddWithValue("@sporcu_id", nesne.SporcuId);
        cmd.Parameters.AddWithValue("@antrenor_id", nesne.AntrenorId);
        cmd.Parameters.AddWithValue("@aktif_mi", nesne.AktifMi ? 1 : 0);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void PasifeAl(int id)
    {
        using var conn = DbHelper.BaglantiOlustur();
        using var cmd = new MySqlCommand(
            "UPDATE antrenman_programlari SET aktif_mi = 0 WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}