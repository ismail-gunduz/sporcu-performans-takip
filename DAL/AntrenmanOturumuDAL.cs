using MySqlConnector;
using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

public class AntrenmanOturumuDAL : IVeriErisim<AntrenmanOturumu>
{
    public void Ekle(AntrenmanOturumu nesne)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            INSERT INTO antrenman_oturumlari
                (sporcu_id, antrenor_id, program_id, tur, tarih, baslangic_saati, bitis_saati, durum)
            VALUES
                (@sporcu_id, @antrenor_id, @program_id, @tur, @tarih, @baslangic_saati, @bitis_saati, @durum);";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@sporcu_id", nesne.SporcuId);
        cmd.Parameters.AddWithValue("@antrenor_id", nesne.AntrenorId);
        cmd.Parameters.AddWithValue("@program_id", (object?)nesne.ProgramId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tur", nesne.Tur);
        cmd.Parameters.AddWithValue("@tarih", nesne.Tarih.Date);
        cmd.Parameters.AddWithValue("@baslangic_saati", nesne.BaslangicSaati);
        cmd.Parameters.AddWithValue("@bitis_saati", nesne.BitisSaati);
        cmd.Parameters.AddWithValue("@durum", nesne.Durum);

        cmd.ExecuteNonQuery();
    }

    public List<AntrenmanOturumu> Listele()
    {
        var liste = new List<AntrenmanOturumu>();

        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            SELECT o.id, o.sporcu_id, o.antrenor_id, o.program_id,
                   o.tur, o.tarih, o.baslangic_saati, o.bitis_saati, o.durum,
                   s.ad_soyad AS sporcu_adi,
                   a.ad_soyad AS antrenor_adi,
                   COALESCE(p.program_adi, '-') AS program_adi
            FROM antrenman_oturumlari o
            INNER JOIN sporcular s ON o.sporcu_id = s.id
            INNER JOIN antrenorler a ON o.antrenor_id = a.id
            LEFT JOIN antrenman_programlari p ON o.program_id = p.id
            ORDER BY o.tarih DESC, o.baslangic_saati ASC;";

        using var cmd = new MySqlCommand(sql, db);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            liste.Add(SatirdanOku(reader));
        }

        return liste;
    }

    public AntrenmanOturumu? IdIleGetir(int id)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            SELECT o.id, o.sporcu_id, o.antrenor_id, o.program_id,
                   o.tur, o.tarih, o.baslangic_saati, o.bitis_saati, o.durum,
                   s.ad_soyad AS sporcu_adi,
                   a.ad_soyad AS antrenor_adi,
                   COALESCE(p.program_adi, '-') AS program_adi
            FROM antrenman_oturumlari o
            INNER JOIN sporcular s ON o.sporcu_id = s.id
            INNER JOIN antrenorler a ON o.antrenor_id = a.id
            LEFT JOIN antrenman_programlari p ON o.program_id = p.id
            WHERE o.id = @id;";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? SatirdanOku(reader) : null;
    }

    public void Guncelle(AntrenmanOturumu nesne)
    {
        PlanliGuncelle(nesne);
    }

    public bool PlanliGuncelle(AntrenmanOturumu nesne)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            UPDATE antrenman_oturumlari
            SET sporcu_id = @sporcu_id,
                antrenor_id = @antrenor_id,
                program_id = @program_id,
                tur = @tur,
                tarih = @tarih,
                baslangic_saati = @baslangic_saati,
                bitis_saati = @bitis_saati,
                durum = @durum
            WHERE id = @id AND durum = 'Planlandi';";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", nesne.Id);
        cmd.Parameters.AddWithValue("@sporcu_id", nesne.SporcuId);
        cmd.Parameters.AddWithValue("@antrenor_id", nesne.AntrenorId);
        cmd.Parameters.AddWithValue("@program_id", (object?)nesne.ProgramId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tur", nesne.Tur);
        cmd.Parameters.AddWithValue("@tarih", nesne.Tarih.Date);
        cmd.Parameters.AddWithValue("@baslangic_saati", nesne.BaslangicSaati);
        cmd.Parameters.AddWithValue("@bitis_saati", nesne.BitisSaati);
        cmd.Parameters.AddWithValue("@durum", nesne.Durum);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Tamamla(int id)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            UPDATE antrenman_oturumlari
            SET durum = 'Tamamlandi'
            WHERE id = @id AND durum = 'Planlandi';";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool IptalEt(int id)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            UPDATE antrenman_oturumlari
            SET durum = 'Iptal'
            WHERE id = @id AND durum = 'Planlandi';";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool SporcuCakismasiVarMi(int sporcuId, DateTime tarih, TimeSpan baslangic, TimeSpan bitis, int? haricId = null)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            SELECT COUNT(*)
            FROM antrenman_oturumlari
            WHERE sporcu_id = @sporcu_id
              AND tarih = @tarih
              AND durum <> 'Iptal'
              AND (@haric_id IS NULL OR id <> @haric_id)
              AND baslangic_saati < @bitis
              AND bitis_saati > @baslangic;";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@sporcu_id", sporcuId);
        cmd.Parameters.AddWithValue("@tarih", tarih.Date);
        cmd.Parameters.AddWithValue("@baslangic", baslangic);
        cmd.Parameters.AddWithValue("@bitis", bitis);
        cmd.Parameters.AddWithValue("@haric_id", (object?)haricId ?? DBNull.Value);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool AntrenorCakismasiVarMi(int antrenorId, DateTime tarih, TimeSpan baslangic, TimeSpan bitis, int? haricId = null)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = @"
            SELECT COUNT(*)
            FROM antrenman_oturumlari
            WHERE antrenor_id = @antrenor_id
              AND tarih = @tarih
              AND durum <> 'Iptal'
              AND (@haric_id IS NULL OR id <> @haric_id)
              AND baslangic_saati < @bitis
              AND bitis_saati > @baslangic;";

        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@antrenor_id", antrenorId);
        cmd.Parameters.AddWithValue("@tarih", tarih.Date);
        cmd.Parameters.AddWithValue("@baslangic", baslangic);
        cmd.Parameters.AddWithValue("@bitis", bitis);
        cmd.Parameters.AddWithValue("@haric_id", (object?)haricId ?? DBNull.Value);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool AntrenorAktifMi(int antrenorId)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = "SELECT aktif_mi FROM antrenorler WHERE id = @id;";
        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", antrenorId);

        var sonuc = cmd.ExecuteScalar();
        return sonuc != null && Convert.ToInt32(sonuc) == 1;
    }

    public bool SporcuAktifMi(int sporcuId)
    {
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = "SELECT durum FROM sporcular WHERE id = @id;";
        using var cmd = new MySqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", sporcuId);

        var sonuc = cmd.ExecuteScalar()?.ToString();
        return sonuc == "Aktif";
    }

    public List<KeyValuePair<int, string>> AktifSporculariGetir()
    {
        var liste = new List<KeyValuePair<int, string>>();
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = "SELECT id, ad_soyad FROM sporcular WHERE durum = 'Aktif' ORDER BY ad_soyad;";
        using var cmd = new MySqlCommand(sql, db);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            liste.Add(new KeyValuePair<int, string>(reader.GetInt32("id"), reader.GetString("ad_soyad")));
        }
        return liste;
    }

    public List<KeyValuePair<int, string>> AktifAntrenorleriGetir()
    {
        var liste = new List<KeyValuePair<int, string>>();
        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = "SELECT id, ad_soyad FROM antrenorler WHERE aktif_mi = 1 ORDER BY ad_soyad;";
        using var cmd = new MySqlCommand(sql, db);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            liste.Add(new KeyValuePair<int, string>(reader.GetInt32("id"), reader.GetString("ad_soyad")));
        }
        return liste;
    }

    public List<KeyValuePair<int?, string>> AktifProgramlariGetir()
    {
        var liste = new List<KeyValuePair<int?, string>>
        {
            new(null, "(Programsız)")
        };

        using var db = DbHelper.BaglantiOlustur();
        db.Open();

        const string sql = "SELECT id, program_adi FROM antrenman_programlari WHERE aktif_mi = 1 ORDER BY program_adi;";
        using var cmd = new MySqlCommand(sql, db);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            liste.Add(new KeyValuePair<int?, string>(reader.GetInt32("id"), reader.GetString("program_adi")));
        }
        return liste;
    }

    private static AntrenmanOturumu SatirdanOku(MySqlDataReader reader)
    {
        int programOrdinal = reader.GetOrdinal("program_id");
        return new AntrenmanOturumu
        {
            Id = reader.GetInt32("id"),
            SporcuId = reader.GetInt32("sporcu_id"),
            AntrenorId = reader.GetInt32("antrenor_id"),
            ProgramId = reader.IsDBNull(programOrdinal) ? null : reader.GetInt32(programOrdinal),
            Tur = reader.GetString("tur"),
            Tarih = reader.GetDateTime("tarih"),
            BaslangicSaati = reader.GetTimeSpan("baslangic_saati"),
            BitisSaati = reader.GetTimeSpan("bitis_saati"),
            Durum = reader.GetString("durum"),
            SporcuAdi = reader.GetString("sporcu_adi"),
            AntrenorAdi = reader.GetString("antrenor_adi"),
            ProgramAdi = reader.GetString("program_adi")
        };
    }
}