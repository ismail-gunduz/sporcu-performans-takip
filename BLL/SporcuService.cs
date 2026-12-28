using System.Globalization;
using SporcuTakip.DAL;
using SporcuTakip.Entities;

namespace SporcuTakip.BLL;

public class SporcuService
{
    private readonly ISporcuDAL dal;

    public SporcuService() : this(new SporcuDAL()) { }
    public SporcuService(ISporcuDAL dal) => this.dal = dal;

    public static SporcuService OrnekOlustur() => new SporcuService(new OrnekSporcuDAL());

    public void Ekle(Sporcu sporcu)
    {
        Dogrula(sporcu);
        dal.Ekle(sporcu);
    }

    public void Guncelle(Sporcu sporcu)
    {
        if (sporcu.Id <= 0) throw new ArgumentException("Listeden sporcu seç.");
        Dogrula(sporcu);
        dal.Guncelle(sporcu);
    }

    public List<Sporcu> Listele() => dal.Listele();

    // Oturum kaydedilmeden hemen önce Simge bu metotla güncel durumu okur.
    public Sporcu? IdIleGetir(int id) => dal.IdIleGetir(id);
    public void PasifeAl(int id) => dal.PasifeAl(id);

    public static List<Sporcu> Filtrele(IEnumerable<Sporcu> liste, string arama, string durum)
    {
        var karsilastir = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
        string metin = arama.Trim();
        return liste.Where(s =>
            (durum == "" || s.Durum == durum) &&
            (karsilastir.IndexOf(s.AdSoyad, metin, CompareOptions.IgnoreCase) >= 0 ||
             karsilastir.IndexOf(s.Brans, metin, CompareOptions.IgnoreCase) >= 0)).ToList();
    }

    private static void Dogrula(Sporcu s)
    {
        s.AdSoyad = s.AdSoyad.Trim();
        s.Brans = s.Brans.Trim();
        if (s.AdSoyad.Length is 0 or > 100)
            throw new ArgumentException("Ad soyad 1–100 karakter olmalı.");
        if (s.Brans.Length is 0 or > 80)
            throw new ArgumentException("Branş 1–80 karakter olmalı.");
        if (s.DogumTarihi.Date < new DateTime(1753, 1, 1) || s.DogumTarihi.Date > DateTime.Today)
            throw new ArgumentException("Geçerli bir doğum tarihi seç.");
        if (s.BoyCm <= 0 || s.KiloKg <= 0)
            throw new ArgumentException("Boy ve kilo pozitif olmalı.");
        if (decimal.Round(s.BoyCm, 2) != s.BoyCm || decimal.Round(s.KiloKg, 2) != s.KiloKg)
            throw new ArgumentException("Boy ve kiloda en fazla iki ondalık basamak kullan.");
        if (s.Durum is not ("Aktif" or "Sakat" or "Pasif"))
            throw new ArgumentException("Geçerli bir durum seç.");
    }
}
