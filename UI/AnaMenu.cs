using SporcuTakip.BLL;

namespace SporcuTakip.UI;

public partial class AnaMenu : Form
{
    private readonly BaglantiService baglanti = new BaglantiService();
    private readonly SporcuService ornekServis = SporcuService.OrnekOlustur();

    public AnaMenu()
    {
        InitializeComponent();
    }

    private void btnOrnek_Click(object sender, EventArgs e)
    {
        using var form = new SporcuForm(ornekServis);
        form.ShowDialog(this);
    }

    private void btnSporcu_Click(object sender, EventArgs e)
    {
        if (!baglanti.Hazir && !BaglantiPenceresiniAc()) return;
        using var form = new SporcuForm();
        form.ShowDialog(this);
    }

    private void btnProgram_Click(object sender, EventArgs e)
    {
        using var form = new AntrenorProgramForm();
        form.ShowDialog(this);
    }

    private void btnOturum_Click(object sender, EventArgs e)
    {
        using var form = new AntrenmanPlanlamaForm();
        form.ShowDialog(this);
    }

    private void btnPerformans_Click(object sender, EventArgs e)
    {
        using var form = new PerformansForm();
        form.ShowDialog(this);
    }

    private void btnBaglanti_Click(object sender, EventArgs e)
    {
        BaglantiPenceresiniAc();
    }

    private bool BaglantiPenceresiniAc()
    {
        using var pencere = new BaglantiForm();
        if (pencere.ShowDialog(this) != DialogResult.OK) return false;
        lblDurum.ForeColor = Color.FromArgb(0, 111, 102);
        lblDurum.Text = pencere.Sonuc;
        return true;
    }
}
