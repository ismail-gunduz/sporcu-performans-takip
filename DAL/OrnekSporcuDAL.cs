using SporcuTakip.Entities;

namespace SporcuTakip.DAL;

// Sadece "Örneklerle dene" düğmesi bu sınıfı kullanır. Hiçbir bağlantı açmaz.
public class OrnekSporcuDAL : ISporcuDAL
{
    private readonly List<Sporcu> kayitlar = new();
    private int siradakiId = 1;

    public OrnekSporcuDAL()
    {
        Ekle(new Sporcu { AdSoyad = "Deniz Örnek", Brans = "Yüzme", DogumTarihi = new DateTime(2003, 6, 12), BoyCm = 176, KiloKg = 69.5m });
        Ekle(new Sporcu { AdSoyad = "Ekin Deneme", Brans = "Atletizm", DogumTarihi = new DateTime(2002, 9, 3), BoyCm = 182, KiloKg = 75, Durum = "Sakat" });
        Ekle(new Sporcu { AdSoyad = "İpek Test", Brans = "Voleybol", DogumTarihi = new DateTime(2004, 3, 15), BoyCm = 179, KiloKg = 72, Durum = "Pasif" });
    }

    // Ekranda düzenlenen nesnenin kaydı kendiliğinden değiştirmesini önler.
    private static Sporcu Kopya(Sporcu s) => new Sporcu
    {
        Id = s.Id, AdSoyad = s.AdSoyad, DogumTarihi = s.DogumTarihi, Brans = s.Brans,
        BoyCm = s.BoyCm, KiloKg = s.KiloKg, Durum = s.Durum
    };

    public void Ekle(Sporcu nesne)
    {
        nesne.Id = siradakiId++;
        kayitlar.Add(Kopya(nesne));
    }

    public List<Sporcu> Listele() => kayitlar.OrderBy(s => s.AdSoyad).Select(Kopya).ToList();

    public Sporcu? IdIleGetir(int id)
    {
        var kayit = kayitlar.Find(s => s.Id == id);
        return kayit == null ? null : Kopya(kayit);
    }

    public void Guncelle(Sporcu nesne)
    {
        int sira = kayitlar.FindIndex(s => s.Id == nesne.Id);
        if (sira < 0) throw new InvalidOperationException("Sporcu bulunamadı.");
        kayitlar[sira] = Kopya(nesne);
    }

    public void PasifeAl(int id)
    {
        var kayit = IdIleGetir(id) ?? throw new InvalidOperationException("Sporcu bulunamadı.");
        kayit.Durum = "Pasif";
        Guncelle(kayit);
    }
}
