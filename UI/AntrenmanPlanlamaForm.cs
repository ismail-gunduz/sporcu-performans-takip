using SporcuTakip.BLL;
using SporcuTakip.Entities;
using static SporcuTakip.UI.AntrenmanArayuzu;

namespace SporcuTakip.UI;

public partial class AntrenmanPlanlamaForm : Form
{
    private readonly AntrenmanOturumuService _service = new();
    private AntrenmanOturumu? _seciliOturum;
    private bool _yukleniyor;

    private readonly ComboBox cmbSporcu = ListeKutusu();
    private readonly ComboBox cmbAntrenor = ListeKutusu();
    private readonly ComboBox cmbProgram = ListeKutusu();
    private readonly ComboBox cmbTur = ListeKutusu();
    private readonly DateTimePicker dtpTarih = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker dtpBaslangic = SaatKutusu();
    private readonly DateTimePicker dtpBitis = SaatKutusu();
    private readonly Button btnKaydet = Dugme("Oturum planla", true);
    private readonly Button btnTamamla = Dugme("Tamamla");
    private readonly Button btnIptal = Dugme("İptal et");
    private readonly Button btnTemizle = Dugme("Temizle / Yenile");

    private readonly ComboBox cmbFiltreSporcu = ListeKutusu();
    private readonly DateTimePicker dtpFiltreTarih = new()
    {
        Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false
    };
    private readonly DataGridView dgvOturumlar = Tablo();
    private readonly Label lblBaslik = Etiket("Yeni oturum", 13, true);
    private readonly Label lblSayac = Etiket("", 11, true);
    private readonly Label lblMesaj = Etiket("");
    private readonly TableLayoutPanel alanlar = Duzen(new[] { -30, -27, -21, -22 }, new[] { 60, 60 });

    private sealed record SecimOgesi(int? Id, string Ad, bool Pasif = false);

    public AntrenmanPlanlamaForm()
    {
        SuspendLayout();
        InitializeComponent();
        ArayuzuOlustur();
        ResumeLayout(true);
        Load += (_, _) => VerileriYukle("Oturum planlamak için sporcu ve antrenör seç. Program seçimi isteğe bağlı.");
    }

    private static DateTimePicker SaatKutusu() => new()
    {
        Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true
    };

    private void ArayuzuOlustur()
    {
        var ekran = Duzen(new[] { -100 }, new[] { 62, 202, 70, -100, 42 });
        btnTemizle.BackColor = Nane;
        btnTemizle.ForeColor = Yesil;
        ekran.Controls.Add(UstBant("Antrenman oturumları", btnTemizle), 0, 0);

        var editor = Duzen(new[] { -100 }, new[] { 49, -100 });
        editor.BackColor = Color.White;
        editor.Margin = new Padding(18, 14, 18, 0);
        editor.Padding = new Padding(12, 6, 12, 6);
        var islemler = Duzen(new[] { -100, 118, 116, 194 }, new[] { -100 });
        islemler.Margin = new Padding(0, 0, 0, 6);
        lblBaslik.Margin = new Padding(4, 0, 0, 0);
        islemler.Controls.Add(lblBaslik, 0, 0);
        btnIptal.ForeColor = Color.Firebrick;
        islemler.Controls.Add(btnIptal, 1, 0);
        islemler.Controls.Add(btnTamamla, 2, 0);
        islemler.Controls.Add(btnKaydet, 3, 0);
        editor.Controls.Add(islemler, 0, 0);

        cmbTur.Items.AddRange(new object[] { "Kardiyo", "Kuvvet" });
        alanlar.Controls.Add(Alan("Sporcu", cmbSporcu), 0, 0);
        alanlar.Controls.Add(Alan("Antrenör", cmbAntrenor), 1, 0);
        var program = Alan("Program (isteğe bağlı)", cmbProgram);
        alanlar.Controls.Add(program, 2, 0);
        alanlar.SetColumnSpan(program, 2);
        alanlar.Controls.Add(Alan("Antrenman türü", cmbTur), 0, 1);
        alanlar.Controls.Add(Alan("Tarih", dtpTarih), 1, 1);
        alanlar.Controls.Add(Alan("Başlangıç", dtpBaslangic), 2, 1);
        alanlar.Controls.Add(Alan("Bitiş", dtpBitis), 3, 1);
        editor.Controls.Add(alanlar, 0, 1);
        ekran.Controls.Add(editor, 0, 1);

        var filtre = Duzen(new[] { -40, -60, 62, 150, 98, 147 }, new[] { -100 });
        filtre.Padding = new Padding(16, 8, 10, 8);
        filtre.Margin = new Padding(18, 12, 18, 0);
        filtre.BackColor = Color.White;
        filtre.Controls.Add(lblSayac, 0, 0);
        cmbFiltreSporcu.AccessibleName = "Sporcu filtresi";
        dtpFiltreTarih.AccessibleName = "Tarih filtresi";
        cmbFiltreSporcu.Anchor = dtpFiltreTarih.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        filtre.Controls.Add(cmbFiltreSporcu, 1, 0);
        var tarih = Etiket("Tarih");
        tarih.TextAlign = ContentAlignment.MiddleCenter;
        filtre.Controls.Add(tarih, 2, 0);
        filtre.Controls.Add(dtpFiltreTarih, 3, 0);
        var filtrele = Dugme("Filtrele");
        var tumu = Dugme("Tümünü göster");
        filtre.Controls.Add(filtrele, 4, 0);
        filtre.Controls.Add(tumu, 5, 0);
        ekran.Controls.Add(filtre, 0, 2);

        dgvOturumlar.Margin = new Padding(18, 0, 18, 0);
        Sutun(dgvOturumlar, "Id", "No", 48);
        Sutun(dgvOturumlar, "Tarih", "Tarih", 107, "dd.MM.yyyy");
        Sutun(dgvOturumlar, "BaslangicSaati", "Başlangıç", 100, @"hh\:mm");
        Sutun(dgvOturumlar, "BitisSaati", "Bitiş", 72, @"hh\:mm");
        Sutun(dgvOturumlar, "SporcuAdi", "Sporcu", 130);
        Sutun(dgvOturumlar, "AntrenorAdi", "Antrenör", 130);
        Sutun(dgvOturumlar, "Tur", "Tür", 86);
        Sutun(dgvOturumlar, "ProgramAdi", "Program", 155);
        Sutun(dgvOturumlar, "Durum", "Durum", 114);
        ekran.Controls.Add(dgvOturumlar, 0, 3);
        lblMesaj.Margin = new Padding(22, 0, 14, 0);
        ekran.Controls.Add(lblMesaj, 0, 4);
        Controls.Add(ekran);

        btnKaydet.Click += (_, _) => Kaydet();
        btnTamamla.Click += (_, _) => OturumuKapat(iptal: false);
        btnIptal.Click += (_, _) => OturumuKapat(iptal: true);
        btnTemizle.Click += (_, _) => VerileriYukle("Form ve filtreler temizlendi. Listeler yenilendi.");
        filtrele.Click += (_, _) => ListeyiYenile("Filtre uygulandı.");
        tumu.Click += (_, _) => { FiltreleriTemizle(); ListeyiYenile("Tüm oturumlar listelendi."); };
        dgvOturumlar.CurrentCellChanged += (_, _) => OturumSecildi();
        dgvOturumlar.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex < 0 || dgvOturumlar.Columns[e.ColumnIndex].Name != "Durum" || e.Value is not string durum) return;
            e.Value = DurumAdi(durum);
            e.CellStyle!.ForeColor = durum switch { "Tamamlandi" => Yesil, "Iptal" => Color.Firebrick, _ => Lacivert };
            e.FormattingApplied = true;
        };
    }

    private static string DurumAdi(string durum) => durum switch
    {
        "Tamamlandi" => "Tamamlandı", "Iptal" => "İptal", "Planlandi" => "Planlandı", _ => durum
    };

    private void VerileriYukle(string mesaj)
    {
        try
        {
            var sporcular = _service.AktifSporculariGetir().Select(x => new SecimOgesi(x.Key, x.Value)).ToList();
            var antrenorler = _service.AktifAntrenorleriGetir().Select(x => new SecimOgesi(x.Key, x.Value)).ToList();
            var programlar = _service.AktifProgramlariGetir().Select(x => new SecimOgesi(x.Key, x.Value)).ToList();
            foreach (var kutu in new[] { cmbSporcu, cmbFiltreSporcu, cmbAntrenor, cmbProgram })
            {
                kutu.DisplayMember = nameof(SecimOgesi.Ad);
                kutu.ValueMember = nameof(SecimOgesi.Id);
            }
            cmbSporcu.DataSource = sporcular.Prepend(new SecimOgesi(null, "Sporcu seç")).ToList();
            cmbFiltreSporcu.DataSource = sporcular.Prepend(new SecimOgesi(null, "Tüm sporcular")).ToList();
            cmbAntrenor.DataSource = antrenorler.Prepend(new SecimOgesi(null, "Antrenör seç")).ToList();
            cmbProgram.DataSource = programlar;
            FiltreleriTemizle();
            ListeyiYenile(mesaj);
        }
        catch (Exception hata) { YuklemeHatasi(hata); }
    }

    private void FiltreleriTemizle()
    {
        if (cmbFiltreSporcu.Items.Count > 0) cmbFiltreSporcu.SelectedIndex = 0;
        dtpFiltreTarih.Value = DateTime.Today;
        dtpFiltreTarih.Checked = false;
    }

    private void ListeyiYenile(string mesaj)
    {
        _yukleniyor = true;
        try
        {
            int? sporcuId = (cmbFiltreSporcu.SelectedItem as SecimOgesi)?.Id;
            DateTime? tarih = dtpFiltreTarih.Checked ? dtpFiltreTarih.Value.Date : null;
            var oturumlar = _service.Filtrele(sporcuId, tarih);
            dgvOturumlar.DataSource = oturumlar;
            YeniOturum();
            lblSayac.Text = $"{oturumlar.Count} oturum";
            if (oturumlar.Count == 0 && (tarih.HasValue || sporcuId.HasValue))
                mesaj = "Filtreye uygun oturum yok. Tüm kayıtlar için “Tümünü göster” düğmesini kullan.";
            Bildir(lblMesaj, mesaj);
        }
        catch (Exception hata) { YuklemeHatasi(hata); }
        finally { _yukleniyor = false; }
    }

    private void YuklemeHatasi(Exception hata)
    {
        dgvOturumlar.DataSource = null;
        YeniOturum();
        alanlar.Enabled = btnKaydet.Enabled = false;
        lblSayac.Text = "Liste alınamadı";
        Bildir(lblMesaj, "Liste yenilenemedi. " + HataMesaji.Acikla(hata), true);
    }

    private void YeniOturum()
    {
        _seciliOturum = null;
        dgvOturumlar.CurrentCell = null;
        dgvOturumlar.ClearSelection();
        lblBaslik.Text = "Yeni oturum";
        btnKaydet.Text = "Oturum planla";
        btnTamamla.Visible = btnIptal.Visible = false;
        btnKaydet.Visible = btnKaydet.Enabled = alanlar.Enabled = true;
        foreach (var kutu in new[] { cmbSporcu, cmbAntrenor, cmbProgram })
        {
            if (kutu.Items.Count > 0) SecenegiGoster(kutu, null, "");
        }
        cmbTur.SelectedIndex = 0;
        dtpTarih.Value = DateTime.Today;
        dtpBaslangic.Value = DateTime.Today.AddHours(10);
        dtpBitis.Value = DateTime.Today.AddHours(11);
    }

    // Pasif kaydı yalnızca bağlı olduğu eski oturumda göster.
    private static void SecenegiGoster(ComboBox kutu, int? id, string ad)
    {
        var secenekler = kutu.Items.Cast<SecimOgesi>().Where(x => !x.Pasif).ToList();
        int sira = secenekler.FindIndex(x => x.Id == id);
        if (sira < 0)
        {
            sira = secenekler.Count;
            secenekler.Add(new SecimOgesi(id, ad + " (pasif)", true));
        }
        if (sira == kutu.Items.Count || kutu.Items.Cast<SecimOgesi>().Any(x => x.Pasif))
            kutu.DataSource = secenekler;
        kutu.SelectedIndex = sira;
    }

    private void OturumSecildi()
    {
        if (_yukleniyor || dgvOturumlar.CurrentRow?.DataBoundItem is not AntrenmanOturumu secili) return;
        if (_seciliOturum == secili) return;
        _seciliOturum = secili;
        lblBaslik.Text = $"Oturum #{secili.Id}   •   {DurumAdi(secili.Durum)}";
        SecenegiGoster(cmbSporcu, secili.SporcuId, secili.SporcuAdi);
        SecenegiGoster(cmbAntrenor, secili.AntrenorId, secili.AntrenorAdi);
        SecenegiGoster(cmbProgram, secili.ProgramId, secili.ProgramAdi);
        cmbTur.SelectedItem = secili.Tur;
        dtpTarih.Value = secili.Tarih;
        dtpBaslangic.Value = DateTime.Today.Add(secili.BaslangicSaati);
        dtpBitis.Value = DateTime.Today.Add(secili.BitisSaati);
        bool planli = secili.Durum == "Planlandi";
        alanlar.Enabled = btnKaydet.Visible = btnTamamla.Visible = btnIptal.Visible = planli;
        btnKaydet.Text = "Oturumu güncelle";
        Bildir(lblMesaj, planli
            ? "Seçili planı düzenleyebilir, tamamlayabilir veya iptal edebilirsin. Yeni oturum için “Temizle / Yenile”yi kullan."
            : "Bu oturum kapalı. Değişiklik yapılamaz. Yeni oturum için “Temizle / Yenile”yi kullan.");
    }

    private AntrenmanOturumu FormdanOturumOlustur()
    {
        if (cmbProgram.SelectedItem is not SecimOgesi { Pasif: false } program)
            throw new InvalidOperationException("Geçerli bir program veya Programsız seçeneğini seç.");
        return new AntrenmanOturumu
        {
            Id = _seciliOturum?.Id ?? 0,
            SporcuId = (cmbSporcu.SelectedItem as SecimOgesi)?.Id ?? 0,
            AntrenorId = (cmbAntrenor.SelectedItem as SecimOgesi)?.Id ?? 0,
            ProgramId = program.Id,
            Tur = cmbTur.Text,
            Tarih = dtpTarih.Value.Date,
            BaslangicSaati = new TimeSpan(dtpBaslangic.Value.Hour, dtpBaslangic.Value.Minute, 0),
            BitisSaati = new TimeSpan(dtpBitis.Value.Hour, dtpBitis.Value.Minute, 0),
            Durum = "Planlandi"
        };
    }

    private void Kaydet()
    {
        try
        {
            var oturum = FormdanOturumOlustur();
            if (_seciliOturum == null) _service.Ekle(oturum);
            else
            {
                if (dgvOturumlar.CurrentRow?.DataBoundItem != _seciliOturum)
                    throw new InvalidOperationException("Güncellenecek oturumu tekrar seç.");
                _service.Guncelle(oturum);
            }
            string sonuc = _seciliOturum == null ? "planlandı" : "güncellendi";
            FiltreleriTemizle();
            ListeyiYenile($"{cmbSporcu.Text} için {oturum.Tarih:dd.MM.yyyy} saat {dtpBaslangic.Text} oturumu {sonuc}.");
        }
        catch (Exception hata) { Bildir(lblMesaj, HataMesaji.Acikla(hata), true); }
    }

    private void OturumuKapat(bool iptal)
    {
        var oturum = _seciliOturum;
        if (oturum == null || oturum.Durum != "Planlandi" || dgvOturumlar.CurrentRow?.DataBoundItem != oturum) return;
        string soru = iptal ? "iptal edilsin mi" : "tamamlansın mı";
        if (!Onayla(this, $"{oturum.SporcuAdi} • {oturum.Tarih:dd.MM.yyyy} {oturum.BaslangicSaati:hh\\:mm}\n" +
            $"Kayıtlı oturum {soru}? Bu işlem geri alınamaz.\nKaydedilmemiş düzenlemeler uygulanmaz.")) return;
        try
        {
            if (iptal) _service.IptalEt(oturum.Id);
            else _service.Tamamla(oturum.Id);
            ListeyiYenile(iptal ? $"Oturum #{oturum.Id} iptal edildi." : $"Oturum #{oturum.Id} tamamlandı.");
        }
        catch (Exception hata) { Bildir(lblMesaj, HataMesaji.Acikla(hata), true); }
    }
}
