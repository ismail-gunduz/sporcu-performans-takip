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

    public Antrenor? IdIleGetir(int id) => id > 0 ? _dal.IdIleGetir(id) : null;

    private static void Dogrula(Antrenor antrenor)
    {
        if (string.IsNullOrWhiteSpace(antrenor.AdSoyad))
            throw new ArgumentException("Antrenörün adı ve soyadı zorunludur.");
        if (string.IsNullOrWhiteSpace(antrenor.UzmanlikBransi))
            throw new ArgumentException("Uzmanlık branşı zorunludur.");
    }

    public void Ekle(Antrenor antrenor)
    {
        Dogrula(antrenor);
        _dal.Ekle(antrenor);
    }

    public void Guncelle(Antrenor antrenor)
    {
        if (antrenor.Id <= 0) throw new ArgumentException("Gecersiz antrenor.");
        Dogrula(antrenor);
        _dal.Guncelle(antrenor);
    }

    public void PasifeAl(int id) => _dal.PasifeAl(id);

    public bool AktifMi(int antrenorId) => IdIleGetir(antrenorId)?.AktifMi == true;
}
