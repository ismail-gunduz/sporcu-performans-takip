using SporcuTakip.BLL;

namespace SporcuTakip.UI;

public partial class BaglantiForm : Form
{
    private readonly BaglantiService servis = new BaglantiService();
    private CancellationTokenSource? istek;
    private string onerilenAd = "";
    public string Sonuc { get; private set; } = "";

    public BaglantiForm()
    {
        InitializeComponent();
        btnMevcut.Visible = servis.KaynakVar;
        btnMevcut.Text = servis.Hazir ? "Tekrar sına" : "Dosyadan sına";
        lblSonuc.ForeColor = Color.FromArgb(70, 94, 117);
        lblSonuc.Text = "Test yalnızca beş proje tablosundaki kayıtları sayar.";
    }

    private void txtKullanici_TextChanged(object sender, EventArgs e)
    {
        // Okulun varsayılan adını öner. Elle değiştirilmişse koru.
        bool otomatik = txtVeritabani.Text == onerilenAd || txtVeritabani.Text.Length == 0;
        string kullanici = txtKullanici.Text.Trim();
        onerilenAd = kullanici.Length > 0 ? "db_" + kullanici : "";
        if (otomatik) txtVeritabani.Text = onerilenAd;
    }

    private async void btnSina_Click(object sender, EventArgs e)
    {
        var ayarlar = new Dictionary<string, string>
        {
            ["Server"] = txtSunucu.Text, ["Port"] = txtPort.Text,
            ["Database"] = txtVeritabani.Text, ["UserID"] = txtKullanici.Text,
            ["Password"] = txtParola.Text
        };
        await KontrolEtAsync(ayarlar);
    }

    private async void btnMevcut_Click(object sender, EventArgs e)
    {
        await KontrolEtAsync(null);
    }

    private async Task KontrolEtAsync(Dictionary<string, string>? ayarlar)
    {
        if (istek != null) return;
        using var iptal = new CancellationTokenSource();
        istek = iptal;
        foreach (Control alan in Controls)
            if (alan is TextBox || alan == btnSina || alan == btnMevcut) alan.Enabled = false;
        lblSonuc.ForeColor = Color.FromArgb(0, 111, 102);
        lblSonuc.Text = "MySQL bağlantısı ve tablolar kontrol ediliyor…";
        try
        {
            Sonuc = await servis.SinaAsync(ayarlar, iptal.Token);
            if (!iptal.IsCancellationRequested) DialogResult = DialogResult.OK;
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        catch (Exception hata)
        {
            if (!IsDisposed)
            {
                lblSonuc.ForeColor = Color.Firebrick;
                lblSonuc.Text = hata is InvalidOperationException
                    ? hata.Message : HataMesaji.Acikla(hata);
            }
        }
        finally
        {
            istek = null;
            if (!IsDisposed)
            {
                foreach (Control alan in Controls)
                    alan.Enabled = true;
            }
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        istek?.Cancel();
        txtParola.Clear();
        base.OnFormClosing(e);
    }
}
