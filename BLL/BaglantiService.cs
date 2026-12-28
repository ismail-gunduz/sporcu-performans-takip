using SporcuTakip.DAL;

namespace SporcuTakip.BLL;

public class BaglantiService
{
    public bool Hazir => DbHelper.OturumAcik;
    public bool KaynakVar => Hazir || DbHelper.DosyaVar;

    public async Task<string> SinaAsync(Dictionary<string, string>? ayarlar, CancellationToken iptal)
    {
        var sonuc = await DbHelper.SinaAsync(ayarlar, iptal);
        return $"Bağlandı • 5 tablo • {sonuc.Sporcu} sporcu\r\nToplam {sonuc.Toplam} kayıt";
    }
}
