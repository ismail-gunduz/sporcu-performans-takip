using SporcuTakip.BLL;
using SporcuTakip.Entities;

namespace SporcuTakip.UI;

public partial class AntrenmanPlanlamaForm : Form
{
    private readonly AntrenmanOturumuService _service = new();
    private int? _seciliOturumId;

    private ComboBox cmbSporcu = null!;
    private ComboBox cmbAntrenor = null!;
    private ComboBox cmbProgram = null!;
    private ComboBox cmbTur = null!;
    private DateTimePicker dtpTarih = null!;
    private DateTimePicker dtpBaslangic = null!;
    private DateTimePicker dtpBitis = null!;
    private ComboBox cmbDurum = null!;
    private Button btnPlanla = null!;
    private Button btnGuncelle = null!;
    private Button btnTemizle = null!;

    private ComboBox cmbFiltreSporcu = null!;
    private DateTimePicker dtpFiltreTarih = null!;
    private Button btnFiltrele = null!;
    private Button btnFiltreTemizle = null!;

    private DataGridView dgvOturumlar = null!;

    private sealed class SecimOgesi
    {
        public int? Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }

    public AntrenmanPlanlamaForm()
    {
        InitializeComponent();
        ArayuzuOlustur();
        Load += AntrenmanPlanlamaForm_Load;
    }

    private void ArayuzuOlustur()
    {
        Controls.Clear();

        Text = "Antrenman Oturumu Planlama";
        Size = new Size(1050, 665);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F);

        var pnlUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(24, 48, 89),
            Padding = new Padding(16, 0, 16, 0)
        };

        var lblBaslik = new Label
        {
            Text = "Antrenman Oturumu Planlama ve Takip",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 14)
        };
        pnlUst.Controls.Add(lblBaslik);

        var grpForm = new GroupBox
        {
            Text = "Oturum Bilgileri",
            Location = new Point(16, 68),
            Size = new Size(1000, 185),
            BackColor = Color.White
        };

        // 1. Satır
        grpForm.Controls.Add(new Label { Text = "Sporcu:", Location = new Point(18, 32), AutoSize = true });
        cmbSporcu = new ComboBox { Location = new Point(115, 28), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        grpForm.Controls.Add(cmbSporcu);

        grpForm.Controls.Add(new Label { Text = "Antrenör:", Location = new Point(340, 32), AutoSize = true });
        cmbAntrenor = new ComboBox { Location = new Point(425, 28), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        grpForm.Controls.Add(cmbAntrenor);

        grpForm.Controls.Add(new Label { Text = "Program:", Location = new Point(650, 32), AutoSize = true });
        cmbProgram = new ComboBox { Location = new Point(730, 28), Width = 245, DropDownStyle = ComboBoxStyle.DropDownList };
        grpForm.Controls.Add(cmbProgram);

        // 2. Satır
        grpForm.Controls.Add(new Label { Text = "Tür:", Location = new Point(18, 76), AutoSize = true });
        cmbTur = new ComboBox { Location = new Point(115, 72), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbTur.Items.AddRange(new object[] { "Kardiyo", "Kuvvet" });
        cmbTur.SelectedIndex = 0;
        grpForm.Controls.Add(cmbTur);

        grpForm.Controls.Add(new Label { Text = "Tarih:", Location = new Point(340, 76), AutoSize = true });
        dtpTarih = new DateTimePicker { Location = new Point(425, 72), Width = 200, Format = DateTimePickerFormat.Short };
        grpForm.Controls.Add(dtpTarih);

        grpForm.Controls.Add(new Label { Text = "Durum:", Location = new Point(650, 76), AutoSize = true });
        cmbDurum = new ComboBox { Location = new Point(730, 72), Width = 245, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbDurum.Items.AddRange(new object[] { "Planlandi", "Tamamlandi", "Iptal" });
        cmbDurum.SelectedIndex = 0;
        grpForm.Controls.Add(cmbDurum);

        // 3. Satır (Saatler ve Butonlar)
        grpForm.Controls.Add(new Label { Text = "Başlangıç:", Location = new Point(18, 122), AutoSize = true });
        dtpBaslangic = new DateTimePicker
        {
            Location = new Point(115, 118),
            Width = 95,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Value = DateTime.Today.AddHours(10)
        };
        grpForm.Controls.Add(dtpBaslangic);

        grpForm.Controls.Add(new Label { Text = "Bitiş:", Location = new Point(225, 122), AutoSize = true });
        dtpBitis = new DateTimePicker
        {
            Location = new Point(265, 118),
            Width = 95,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Value = DateTime.Today.AddHours(11)
        };
        grpForm.Controls.Add(dtpBitis);

        btnPlanla = new Button
        {
            Text = "Oturum Planla",
            Location = new Point(425, 115),
            Size = new Size(165, 36),
            BackColor = Color.FromArgb(30, 126, 52),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        btnPlanla.Click += BtnPlanla_Click;
        grpForm.Controls.Add(btnPlanla);

        btnGuncelle = new Button
        {
            Text = "Oturumu Güncelle",
            Enabled = false,
            Location = new Point(605, 115),
            Size = new Size(195, 36),
            BackColor = Color.FromArgb(24, 48, 89),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        btnGuncelle.Click += BtnGuncelle_Click;
        grpForm.Controls.Add(btnGuncelle);

        btnTemizle = new Button
        {
            Text = "Temizle / Yenile",
            Location = new Point(815, 115),
            Size = new Size(160, 36),
            BackColor = Color.FromArgb(108, 117, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnTemizle.Click += (_, _) => FormuSifirla();
        grpForm.Controls.Add(btnTemizle);

        // Filtreleme Paneli
        var pnlFiltre = new Panel
        {
            Location = new Point(16, 262),
            Size = new Size(1000, 44),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        pnlFiltre.Controls.Add(new Label { Text = "Sporcu Filtre:", Location = new Point(14, 12), AutoSize = true });
        cmbFiltreSporcu = new ComboBox
        {
            Location = new Point(108, 8),
            Width = 210,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlFiltre.Controls.Add(cmbFiltreSporcu);

        pnlFiltre.Controls.Add(new Label { Text = "Tarih Filtre:", Location = new Point(340, 12), AutoSize = true });
        dtpFiltreTarih = new DateTimePicker
        {
            Location = new Point(420, 8),
            Width = 145,
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = true,
            Checked = false
        };
        pnlFiltre.Controls.Add(dtpFiltreTarih);

        btnFiltrele = new Button
        {
            Text = "Filtrele",
            Location = new Point(580, 6),
            Size = new Size(110, 30),
            BackColor = Color.FromArgb(24, 48, 89),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnFiltrele.Click += (_, _) => ListeyiYenile();
        pnlFiltre.Controls.Add(btnFiltrele);

        btnFiltreTemizle = new Button
        {
            Text = "Tümünü Göster",
            Location = new Point(700, 6),
            Size = new Size(125, 30),
            BackColor = Color.FromArgb(108, 117, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnFiltreTemizle.Click += (_, _) =>
        {
            if (cmbFiltreSporcu.Items.Count > 0)
                cmbFiltreSporcu.SelectedIndex = 0;
            dtpFiltreTarih.Checked = false;
            ListeyiYenile();
        };
        pnlFiltre.Controls.Add(btnFiltreTemizle);

        dgvOturumlar = new DataGridView
        {
            Location = new Point(16, 314),
            Size = new Size(1000, 295),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        dgvOturumlar.CellClick += DgvOturumlar_CellClick;

        Controls.Add(pnlUst);
        Controls.Add(grpForm);
        Controls.Add(pnlFiltre);
        Controls.Add(dgvOturumlar);
    }

    private void AntrenmanPlanlamaForm_Load(object? sender, EventArgs e)
    {
        VerileriYukle();
    }

    private void VerileriYukle()
    {
        try
        {
            var aktifSporcular = _service.AktifSporculariGetir();
            var sporcular = aktifSporcular
                .Select(x => new SecimOgesi { Id = x.Key, Ad = x.Value })
                .ToList();
            cmbSporcu.DataSource = sporcular;
            cmbSporcu.DisplayMember = nameof(SecimOgesi.Ad);
            cmbSporcu.ValueMember = nameof(SecimOgesi.Id);

            var filtreSporcular = new List<SecimOgesi>
            {
                new() { Id = null, Ad = "Tüm Sporcular" }
            };
            filtreSporcular.AddRange(aktifSporcular.Select(x => new SecimOgesi { Id = x.Key, Ad = x.Value }));
            cmbFiltreSporcu.DataSource = filtreSporcular;
            cmbFiltreSporcu.DisplayMember = nameof(SecimOgesi.Ad);
            cmbFiltreSporcu.ValueMember = nameof(SecimOgesi.Id);

            var antrenorler = _service.AktifAntrenorleriGetir()
                .Select(x => new SecimOgesi { Id = x.Key, Ad = x.Value })
                .ToList();
            cmbAntrenor.DataSource = antrenorler;
            cmbAntrenor.DisplayMember = nameof(SecimOgesi.Ad);
            cmbAntrenor.ValueMember = nameof(SecimOgesi.Id);

            var programlar = _service.AktifProgramlariGetir()
                .Select(x => new SecimOgesi { Id = x.Key, Ad = x.Value })
                .ToList();
            cmbProgram.DataSource = programlar;
            cmbProgram.DisplayMember = nameof(SecimOgesi.Ad);
            cmbProgram.ValueMember = nameof(SecimOgesi.Id);

            ListeyiYenile();
        }
        catch (Exception ex)
        {
            MessageBox.Show(HataMesaji.Acikla(ex), "Bağlantı / Veri Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ListeyiYenile()
    {
        // Filtre değişince önceki satırın kimliğiyle güncelleme yapılmasın.
        OturumSeciminiTemizle();
        try
        {
            int? filtreSporcuId = (cmbFiltreSporcu.SelectedItem as SecimOgesi)?.Id;
            DateTime? filtreTarih = dtpFiltreTarih.Checked ? dtpFiltreTarih.Value.Date : null;

            var oturumlar = _service.Filtrele(filtreSporcuId, filtreTarih);
            dgvOturumlar.DataSource = oturumlar;
            dgvOturumlar.CurrentCell = null;
            dgvOturumlar.ClearSelection();

            if (dgvOturumlar.Columns["SporcuId"] != null) dgvOturumlar.Columns["SporcuId"]!.Visible = false;
            if (dgvOturumlar.Columns["AntrenorId"] != null) dgvOturumlar.Columns["AntrenorId"]!.Visible = false;
            if (dgvOturumlar.Columns["ProgramId"] != null) dgvOturumlar.Columns["ProgramId"]!.Visible = false;

            if (dgvOturumlar.Columns["Id"] != null) dgvOturumlar.Columns["Id"]!.HeaderText = "No";
            if (dgvOturumlar.Columns["SporcuAdi"] != null) dgvOturumlar.Columns["SporcuAdi"]!.HeaderText = "Sporcu";
            if (dgvOturumlar.Columns["AntrenorAdi"] != null) dgvOturumlar.Columns["AntrenorAdi"]!.HeaderText = "Antrenör";
            if (dgvOturumlar.Columns["ProgramAdi"] != null) dgvOturumlar.Columns["ProgramAdi"]!.HeaderText = "Program";
            if (dgvOturumlar.Columns["Tur"] != null) dgvOturumlar.Columns["Tur"]!.HeaderText = "Tür";
            if (dgvOturumlar.Columns["Tarih"] != null) dgvOturumlar.Columns["Tarih"]!.HeaderText = "Tarih";
            if (dgvOturumlar.Columns["BaslangicSaati"] != null) dgvOturumlar.Columns["BaslangicSaati"]!.HeaderText = "Başlangıç";
            if (dgvOturumlar.Columns["BitisSaati"] != null) dgvOturumlar.Columns["BitisSaati"]!.HeaderText = "Bitiş";
            if (dgvOturumlar.Columns["Durum"] != null) dgvOturumlar.Columns["Durum"]!.HeaderText = "Durum";
        }
        catch (Exception ex)
        {
            MessageBox.Show(HataMesaji.Acikla(ex), "Listeleme Uyarısı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private AntrenmanOturumu FormdanOturumOlustur()
    {
        int sporcuId = (cmbSporcu.SelectedItem as SecimOgesi)?.Id ?? 0;
        int antrenorId = (cmbAntrenor.SelectedItem as SecimOgesi)?.Id ?? 0;
        if (cmbProgram.SelectedItem is not SecimOgesi program)
            throw new InvalidOperationException("Geçerli bir program veya Programsız seçeneğini seçin.");

        return new AntrenmanOturumu
        {
            Id = _seciliOturumId ?? 0,
            SporcuId = sporcuId,
            AntrenorId = antrenorId,
            ProgramId = program.Id,
            Tur = cmbTur.SelectedItem?.ToString() ?? "Kardiyo",
            Tarih = dtpTarih.Value.Date,
            BaslangicSaati = new TimeSpan(dtpBaslangic.Value.Hour, dtpBaslangic.Value.Minute, 0),
            BitisSaati = new TimeSpan(dtpBitis.Value.Hour, dtpBitis.Value.Minute, 0),
            Durum = cmbDurum.SelectedItem?.ToString() ?? "Planlandi"
        };
    }

    private void BtnPlanla_Click(object? sender, EventArgs e)
    {
        try
        {
            var oturum = FormdanOturumOlustur();
            _service.Ekle(oturum);
            MessageBox.Show("Antrenman oturumu başarıyla planlandı.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuSifirla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(HataMesaji.Acikla(ex), "Planlama Uyarısı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_seciliOturumId == null || dgvOturumlar.CurrentRow?.DataBoundItem is not AntrenmanOturumu satir
                || satir.Id != _seciliOturumId)
            {
                MessageBox.Show("Lütfen önce alttaki tablodan güncellenecek bir oturum seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var oturum = FormdanOturumOlustur();
            _service.Guncelle(oturum);
            MessageBox.Show("Antrenman oturumu güncellendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuSifirla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(HataMesaji.Acikla(ex), "Güncelleme Uyarısı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DgvOturumlar_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvOturumlar.Rows[e.RowIndex].DataBoundItem is AntrenmanOturumu secili)
        {
            _seciliOturumId = secili.Id;
            cmbSporcu.SelectedValue = secili.SporcuId;
            cmbAntrenor.SelectedValue = secili.AntrenorId;
            // WinForms SelectedValue ile null arayamaz. Programsız satırın kendi seçim öğesi var.
            cmbProgram.SelectedItem = cmbProgram.Items.Cast<SecimOgesi>()
                .FirstOrDefault(p => p.Id == secili.ProgramId);
            btnGuncelle.Enabled = secili.Durum == "Planlandi";
            cmbTur.SelectedItem = secili.Tur;
            dtpTarih.Value = secili.Tarih;
            dtpBaslangic.Value = DateTime.Today.Add(secili.BaslangicSaati);
            dtpBitis.Value = DateTime.Today.Add(secili.BitisSaati);
            cmbDurum.SelectedItem = secili.Durum;
        }
    }

    private void OturumSeciminiTemizle()
    {
        _seciliOturumId = null;
        btnGuncelle.Enabled = false;
        if (cmbSporcu.Items.Count > 0) cmbSporcu.SelectedIndex = 0;
        if (cmbAntrenor.Items.Count > 0) cmbAntrenor.SelectedIndex = 0;
        if (cmbProgram.Items.Count > 0) cmbProgram.SelectedIndex = 0;
        cmbTur.SelectedIndex = 0;
        cmbDurum.SelectedIndex = 0;
        dtpTarih.Value = DateTime.Today;
        dtpBaslangic.Value = DateTime.Today.AddHours(10);
        dtpBitis.Value = DateTime.Today.AddHours(11);
    }

    private void FormuSifirla()
    {
        OturumSeciminiTemizle();
        VerileriYukle();
    }
}
