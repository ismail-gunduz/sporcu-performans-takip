using System.Globalization;
using SporcuTakip.BLL;
using SporcuTakip.Entities;

namespace SporcuTakip.UI;

public partial class SporcuForm : Form
{
    private readonly SporcuService servis;
    private List<Sporcu> kayitlar = new();
    private int seciliId;

    public SporcuForm()
    {
        InitializeComponent();
        servis = new SporcuService();
    }

    // Menüden sadece örnek veri seçilince kullanılır.
    public SporcuForm(SporcuService ornekServis) : this()
    {
        servis = ornekServis;
        lblKaynak.Text = "ÖRNEK MODU    /    Kayıtlar uygulama kapanınca silinir.";
        Text = "Sporcu yönetimi • Örnek modu";
    }

    private void SporcuForm_Shown(object sender, EventArgs e)
    {
        cmbDurum.Items.AddRange(new object[] { "Aktif", "Sakat", "Pasif" });
        cmbFiltre.Items.AddRange(new object[] { "Tümü", "Aktif", "Sakat", "Pasif" });
        SutunlariHazirla();
        FormuTemizle();
        cmbFiltre.SelectedIndex = 0;
        ListeyiYenile();
    }

    private void SutunlariHazirla()
    {
        gridSporcu.AutoGenerateColumns = false;
        gridSporcu.EnableHeadersVisualStyles = false;
        gridSporcu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 41, 65);
        gridSporcu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridSporcu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 247, 235);
        gridSporcu.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 41, 65);
        gridSporcu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        Sutun(nameof(Sporcu.AdSoyad), "Ad soyad", 155);
        Sutun(nameof(Sporcu.Brans), "Branş", 112);
        Sutun(nameof(Sporcu.DogumTarihi), "Doğum", 110, "dd.MM.yyyy");
        Sutun(nameof(Sporcu.BoyCm), "Boy (cm)", 86, "0.##");
        Sutun(nameof(Sporcu.KiloKg), "Kilo (kg)", 83, "0.##");
        Sutun(nameof(Sporcu.Durum), "Durum", 83);
    }

    private void Sutun(string alan, string baslik, int genislik, string bicim = "")
    {
        var sutun = new DataGridViewTextBoxColumn
        {
            DataPropertyName = alan, HeaderText = baslik, FillWeight = genislik,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        sutun.DefaultCellStyle.Format = bicim;
        gridSporcu.Columns.Add(sutun);
    }

    private void ListeyiYenile(string mesaj = "")
    {
        try
        {
            kayitlar = servis.Listele();
            FiltreUygula();
            btnKaydet.Enabled = true;
            Bildir(mesaj);
        }
        catch (Exception hata)
        {
            kayitlar.Clear();
            FiltreUygula();
            btnKaydet.Enabled = false;
            Bildir(mesaj + " " + HataMesaji.Acikla(hata), true);
        }
    }

    private void FiltreUygula()
    {
        string durum = cmbFiltre.SelectedIndex > 0 ? cmbFiltre.Text : "";
        var sonuc = SporcuService.Filtrele(kayitlar, txtAra.Text, durum);
        gridSporcu.DataSource = sonuc;
        gridSporcu.ClearSelection();
        lblToplam.Text = $"{sonuc.Count} / {kayitlar.Count} sporcu     •     Düzenlemek için satıra tıkla veya Enter'a bas.";
        if (seciliId != 0 && !sonuc.Any(s => s.Id == seciliId)) FormuTemizle();
    }

    private void FiltreDegisti(object sender, EventArgs e) => FiltreUygula();

    private void btnYenile_Click(object sender, EventArgs e)
    {
        FormuTemizle();
        ListeyiYenile();
    }

    private void FormuTemizle()
    {
        seciliId = 0;
        lblForm.Text = "Yeni sporcu";
        txtAd.Clear();
        txtBrans.Clear();
        txtBoy.Clear();
        txtKilo.Clear();
        dtDogum.Value = DateTime.Today.AddYears(-20);
        dtDogum.ShowCheckBox = true;
        dtDogum.Checked = false;
        cmbDurum.SelectedIndex = 0;
        btnKaydet.Text = "Kaydet";
        btnPasif.Enabled = false;
        gridSporcu.ClearSelection();
        Bildir("");
    }

    private void btnYeni_Click(object sender, EventArgs e)
    {
        FormuTemizle();
        txtAd.Focus();
    }

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private static decimal SayiOku(string metin, string alan)
    {
        if (!decimal.TryParse(metin.Replace('.', ','), NumberStyles.Number & ~NumberStyles.AllowThousands, Turkce, out decimal sayi))
            throw new ArgumentException(alan + " için sayısal bir değer gir.");
        return sayi;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        try
        {
            if (!dtDogum.Checked) throw new ArgumentException("Doğum tarihini seç.");
            var sporcu = new Sporcu
            {
                Id = seciliId,
                AdSoyad = txtAd.Text,
                DogumTarihi = dtDogum.Value.Date,
                Brans = txtBrans.Text,
                BoyCm = SayiOku(txtBoy.Text, "Boy"),
                KiloKg = SayiOku(txtKilo.Text, "Kilo"),
                Durum = cmbDurum.Text
            };
            bool yeni = seciliId == 0;
            if (yeni) servis.Ekle(sporcu);
            else servis.Guncelle(sporcu);
            IslemSonrasi(yeni ? "Sporcu eklendi." : "Sporcu güncellendi.");
        }
        catch (Exception hata)
        {
            Bildir(HataMesaji.Acikla(hata), true);
        }
    }

    private void IslemSonrasi(string mesaj)
    {
        FormuTemizle();
        txtAra.Clear();
        cmbFiltre.SelectedIndex = 0;
        ListeyiYenile(mesaj);
    }

    private void btnPasif_Click(object sender, EventArgs e)
    {
        if (seciliId == 0) return;
        try
        {
            servis.PasifeAl(seciliId);
            IslemSonrasi("Sporcu pasife alındı. Geçmiş kayıtları korundu.");
        }
        catch (Exception hata)
        {
            Bildir(HataMesaji.Acikla(hata), true);
        }
    }

    private void gridSporcu_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) Duzenle(e.RowIndex);
    }

    private void gridSporcu_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || gridSporcu.CurrentRow == null) return;
        e.SuppressKeyPress = true;
        Duzenle(gridSporcu.CurrentRow.Index);
    }

    private void Duzenle(int sira)
    {
        if (gridSporcu.Rows[sira].DataBoundItem is not Sporcu s) return;
        seciliId = s.Id;
        lblForm.Text = "Sporcu düzenle";
        txtAd.Text = s.AdSoyad;
        txtBrans.Text = s.Brans;
        dtDogum.Value = s.DogumTarihi;
        dtDogum.Checked = true;
        txtBoy.Text = s.BoyCm.ToString("0.##", Turkce);
        txtKilo.Text = s.KiloKg.ToString("0.##", Turkce);
        cmbDurum.SelectedItem = s.Durum;
        btnKaydet.Text = "Güncelle";
        btnPasif.Enabled = s.Durum != "Pasif";
        Bildir("");
    }

    private void Bildir(string mesaj, bool hata = false)
    {
        lblMesaj.ForeColor = hata ? Color.Firebrick : Color.FromArgb(0, 111, 102);
        lblMesaj.Text = mesaj.Trim();
    }
}
