namespace SporcuTakip.Entities;

public class AntrenmanProgrami
{
    public int Id { get; set; }
    public string ProgramAdi { get; set; } = string.Empty;
    public string Hedef { get; set; } = string.Empty;
    public int SporcuId { get; set; }
    public int AntrenorId { get; set; }
    public bool AktifMi { get; set; } = true;
}