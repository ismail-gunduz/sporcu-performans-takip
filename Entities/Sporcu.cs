namespace SporcuTakip.Entities;

public class Sporcu : Kisi
{
    private decimal boyCm;
    private decimal kiloKg;

    public DateTime DogumTarihi { get; set; }
    public string Brans { get; set; } = "";
    public string Durum { get; set; } = "Aktif";

    public decimal BoyCm
    {
        get => boyCm;
        set
        {
            if (value <= 0 || value > 999.99m)
                throw new ArgumentException("Boy 0'dan büyük ve en fazla 999,99 cm olmalı.");
            boyCm = value;
        }
    }

    public decimal KiloKg
    {
        get => kiloKg;
        set
        {
            if (value <= 0 || value > 999.99m)
                throw new ArgumentException("Kilo 0'dan büyük ve en fazla 999,99 kg olmalı.");
            kiloKg = value;
        }
    }
}
