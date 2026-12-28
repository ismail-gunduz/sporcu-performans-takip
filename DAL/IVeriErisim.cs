namespace SporcuTakip.DAL;

public interface IVeriErisim<T>
{
    void Ekle(T nesne);
    List<T> Listele();
    void Guncelle(T nesne);
}
