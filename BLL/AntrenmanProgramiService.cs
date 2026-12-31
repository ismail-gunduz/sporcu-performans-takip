using SporcuTakip.DAL;
using SporcuTakip.Entities;

namespace SporcuTakip.BLL;

public class AntrenmanProgramiService
{
    private readonly AntrenmanProgramiDAL _dal = new();
    private readonly AntrenorService _antrenorService = new();

    public List<AntrenmanProgrami> Listele() => _dal.Listele();
    public AntrenmanProgrami? IdIleGetir(int id) => id > 0 ? _dal.IdIleGetir(id) : null;

    public void Ekle(AntrenmanProgrami program)
    {
        Dogrula(program);
        if (!_antrenorService.AktifMi(program.AntrenorId))
            throw new InvalidOperationException("Pasif veya bulunamayan antrenore program atanamaz.");
        program.AktifMi = true;
        _dal.Ekle(program);
    }

    public void Guncelle(AntrenmanProgrami program)
    {
        if (program.Id <= 0) throw new ArgumentException("Gecersiz program.");
        Dogrula(program);
        var mevcut = IdIleGetir(program.Id) ?? throw new InvalidOperationException("Program bulunamadı.");
        program.AktifMi = mevcut.AktifMi;
        if ((mevcut.AktifMi || mevcut.AntrenorId != program.AntrenorId) && !_antrenorService.AktifMi(program.AntrenorId))
            throw new InvalidOperationException("Pasif veya bulunamayan antrenöre program atanamaz.");
        _dal.Guncelle(program);
    }

    public void PasifeAl(int id) => _dal.PasifeAl(id);

    public (bool Bulundu, bool AktifMi, int SporcuId, int AntrenorId) ProgramBilgisiGetir(int programId)
    {
        var p = IdIleGetir(programId);
        if (p == null) return (false, false, 0, 0);
        return (true, p.AktifMi, p.SporcuId, p.AntrenorId);
    }

    private static void Dogrula(AntrenmanProgrami program)
    {
        if (string.IsNullOrWhiteSpace(program.ProgramAdi))
            throw new ArgumentException("Program adi zorunludur.");
        if (string.IsNullOrWhiteSpace(program.Hedef))
            throw new ArgumentException("Program hedefi zorunludur.");
        if (program.SporcuId <= 0 || program.AntrenorId <= 0)
            throw new ArgumentException("Sporcu ve antrenor secilmelidir.");
    }
}
