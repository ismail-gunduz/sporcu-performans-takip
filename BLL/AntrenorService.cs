using SporcuTakip.DAL;
using SporcuTakip.Entities;

namespace SporcuTakip.BLL;

public class AntrenorService
{
    private readonly AntrenorDAL _dal = new();

    public List<Antrenor> Listele(string? bransFiltre = null)
    {
        var liste = _dal.Listele();
        if (string.IsNullOrWhiteSpace(bransFiltre)) return liste;
        return liste
            .Where(x => x.UzmanlikBransi.Contains(bransFiltre.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void Ekle(Antrenor antrenor)
    {
        if (string.IsNullOrWhiteSpace(antrenor.AdSoyad))
            throw new ArgumentException("Antrenor adi soyadi zorunludur.");
        if (string.IsNullOrWhiteSpace(antrenor.UzmanlikBransi))
            throw new ArgumentException("Uzmanlik bransi zorunludur.");
        _dal.Ekle(antrenor);
    }

    public void Guncelle(Antrenor antrenor)
    {
        if (antrenor.Id <= 0) throw new ArgumentException("Gecersiz antrenor.");
        if (string.IsNullOrWhiteSpace(antrenor.AdSoyad))
            throw new ArgumentException("Antrenor adi soyadi zorunludur.");
        _dal.Guncelle(antrenor);
    }

    public void PasifeAl(int id) => _dal.PasifeAl(id);

    public bool AktifMi(int antrenorId)
    {
        var kayit = _dal.Listele().FirstOrDefault(x => x.Id == antrenorId);
        return kayit != null && kayit.AktifMi;
    }
}