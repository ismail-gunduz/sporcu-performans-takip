namespace SporcuTakip.Entities;

public class AntrenmanOturumu
{
    public int Id { get; set; }
    public int SporcuId { get; set; }
    public int AntrenorId { get; set; }
    public int? ProgramId { get; set; }
    public string Tur { get; set; } = "Kardiyo";
    public DateTime Tarih { get; set; } = DateTime.Today;
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
    public string Durum { get; set; } = "Planlandi";

    // Tabloda isimleri göstermek için yardımcı alanlar
    public string SporcuAdi { get; set; } = string.Empty;
    public string AntrenorAdi { get; set; } = string.Empty;
    public string ProgramAdi { get; set; } = string.Empty;
}