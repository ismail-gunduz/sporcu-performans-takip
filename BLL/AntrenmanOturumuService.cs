using SporcuTakip.DAL;
using SporcuTakip.Entities;

namespace SporcuTakip.BLL;

public class AntrenmanOturumuService
{
    private readonly AntrenmanOturumuDAL _dal = new();
    private readonly AntrenmanProgramiService _programService = new();

    public List<AntrenmanOturumu> Listele()
    {
        return _dal.Listele();
    }

    public List<AntrenmanOturumu> Filtrele(int? sporcuId, DateTime? tarih)
    {
        var liste = _dal.Listele();

        if (sporcuId.HasValue && sporcuId.Value > 0)
            liste = liste.Where(x => x.SporcuId == sporcuId.Value).ToList();

        if (tarih.HasValue)
            liste = liste.Where(x => x.Tarih.Date == tarih.Value.Date).ToList();

        return liste;
    }

    public AntrenmanOturumu? IdIleGetir(int id)
    {
        if (id <= 0)
            return null;

        return _dal.IdIleGetir(id);
    }

    public void Ekle(AntrenmanOturumu oturum)
    {
        if (string.IsNullOrWhiteSpace(oturum.Durum))
            oturum.Durum = "Planlandi";

        if (oturum.Durum != "Planlandi")
            throw new InvalidOperationException("Yeni oluşturulan oturumun durumu 'Planlandi' olmalıdır.");

        OturumDogrula(oturum, haricId: null);
        _dal.Ekle(oturum);
    }

    public void Guncelle(AntrenmanOturumu oturum)
    {
        if (oturum.Id <= 0)
            throw new InvalidOperationException("Güncellenecek geçerli bir oturum seçilmelidir.");

        var mevcut = _dal.IdIleGetir(oturum.Id)
            ?? throw new InvalidOperationException("Seçilen antrenman oturumu bulunamadı.");

        if (mevcut.Durum != "Planlandi")
            throw new InvalidOperationException($"Bu oturum '{mevcut.Durum}' durumunda olduğu için değiştirilemez.");

        bool islemBasarili;

        if (oturum.Durum == "Iptal")
        {
            TemelAlanlariDogrula(oturum);
            islemBasarili = _dal.IptalEt(oturum.Id);
        }
        else if (oturum.Durum == "Tamamlandi")
        {
            TemelAlanlariDogrula(oturum);
            islemBasarili = _dal.Tamamla(oturum.Id);
        }
        else
        {
            OturumDogrula(oturum, haricId: oturum.Id);
            islemBasarili = _dal.PlanliGuncelle(oturum);
        }

        if (!islemBasarili)
            GuncelDurumuTekrarOkuVeHataFirlat(oturum.Id);
    }

    public void Tamamla(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Geçerli bir oturum seçilmelidir.");

        var mevcut = _dal.IdIleGetir(id)
            ?? throw new InvalidOperationException("Seçilen antrenman oturumu bulunamadı.");

        if (mevcut.Durum != "Planlandi")
            throw new InvalidOperationException($"Bu oturum '{mevcut.Durum}' durumunda olduğu için tamamlanamaz.");

        if (!_dal.Tamamla(id))
            GuncelDurumuTekrarOkuVeHataFirlat(id);
    }

    public void IptalEt(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Geçerli bir oturum seçilmelidir.");

        var mevcut = _dal.IdIleGetir(id)
            ?? throw new InvalidOperationException("Seçilen antrenman oturumu bulunamadı.");

        if (mevcut.Durum != "Planlandi")
            throw new InvalidOperationException($"Bu oturum '{mevcut.Durum}' durumunda olduğu için iptal edilemez.");

        if (!_dal.IptalEt(id))
            GuncelDurumuTekrarOkuVeHataFirlat(id);
    }

    private void GuncelDurumuTekrarOkuVeHataFirlat(int id)
    {
        var guncelKayit = _dal.IdIleGetir(id);
        if (guncelKayit == null)
            throw new InvalidOperationException("Oturum kaydı bulunamadı.");

        throw new InvalidOperationException(
            $"Bu oturum şu anda '{guncelKayit.Durum}' durumunda olduğu için işlem gerçekleştirilemedi.");
    }

    public List<KeyValuePair<int, string>> AktifSporculariGetir() => _dal.AktifSporculariGetir();

    public List<KeyValuePair<int, string>> AktifAntrenorleriGetir() => _dal.AktifAntrenorleriGetir();

    public List<KeyValuePair<int?, string>> AktifProgramlariGetir() => _dal.AktifProgramlariGetir();

    private void OturumDogrula(AntrenmanOturumu oturum, int? haricId)
    {
        TemelAlanlariDogrula(oturum);

        if (!_dal.SporcuAktifMi(oturum.SporcuId))
            throw new InvalidOperationException("Seçilen sporcu aktif durumda değil; oturum planlanamaz.");

        if (!_dal.AntrenorAktifMi(oturum.AntrenorId))
            throw new InvalidOperationException("Pasif antrenöre oturum atanamaz.");

        if (oturum.ProgramId.HasValue)
        {
            var program = _programService.Listele()
                .FirstOrDefault(p => p.Id == oturum.ProgramId.Value);

            if (program == null || !program.AktifMi)
                throw new InvalidOperationException("Seçilen antrenman programı bulunamadı veya pasif durumda. Lütfen geçerli bir program seçin.");

            if (program.SporcuId != oturum.SporcuId)
                throw new InvalidOperationException("Seçilen program bu sporcuya ait değil.");

            if (program.AntrenorId != oturum.AntrenorId)
                throw new InvalidOperationException("Seçilen program bu antrenöre ait değil.");
        }

        if (_dal.SporcuCakismasiVarMi(oturum.SporcuId, oturum.Tarih, oturum.BaslangicSaati, oturum.BitisSaati, haricId))
            throw new InvalidOperationException("Seçilen sporcunun bu tarih ve saat aralığında çakışan başka bir oturumu var.");

        if (_dal.AntrenorCakismasiVarMi(oturum.AntrenorId, oturum.Tarih, oturum.BaslangicSaati, oturum.BitisSaati, haricId))
            throw new InvalidOperationException("Seçilen antrenörün bu tarih ve saat aralığında çakışan başka bir oturumu var.");
    }

    private static void TemelAlanlariDogrula(AntrenmanOturumu oturum)
    {
        if (oturum.SporcuId <= 0)
            throw new InvalidOperationException("Lütfen bir sporcu seçin.");

        if (oturum.AntrenorId <= 0)
            throw new InvalidOperationException("Lütfen bir antrenör seçin.");

        if (oturum.Tur != "Kardiyo" && oturum.Tur != "Kuvvet")
            throw new InvalidOperationException("Antrenman türü 'Kardiyo' veya 'Kuvvet' olmalıdır.");

        if (oturum.Durum != "Planlandi" && oturum.Durum != "Tamamlandi" && oturum.Durum != "Iptal")
            throw new InvalidOperationException("Geçersiz oturum durumu.");

        if (oturum.BitisSaati <= oturum.BaslangicSaati)
            throw new InvalidOperationException("Bitiş saati, başlangıç saatinden sonra olmalıdır.");
    }
}