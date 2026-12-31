using SporcuTakip.DAL;
using SporcuTakip.Entities;

namespace SporcuTakip.BLL;

public class AntrenmanOturumuService
{
    private readonly AntrenmanOturumuDAL _dal = new();

    public List<AntrenmanOturumu> Listele()
    {
        return _dal.Listele();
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
            throw new InvalidOperationException("Yalnızca 'Planlandi' durumundaki oturumlar değiştirilebilir.");

        if (oturum.Durum != "Iptal")
        {
            OturumDogrula(oturum, haricId: oturum.Id);
        }
        else
        {
            TemelAlanlariDogrula(oturum);
        }

        _dal.Guncelle(oturum);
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