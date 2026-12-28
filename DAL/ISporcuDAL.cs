using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

// Sporcuya özgü işlemler diğer üyelerin arayüzünü değiştirmez.
public interface ISporcuDAL : IVeriErisim<Sporcu>
{
    Sporcu? IdIleGetir(int id);
    void PasifeAl(int id);
}
