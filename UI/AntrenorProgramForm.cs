using SporcuTakip.BLL;
using SporcuTakip.Entities;

namespace SporcuTakip.UI;

public partial class AntrenorProgramForm : Form
{
    private readonly AntrenorService _antrenorService = new();
    private readonly AntrenmanProgramiService _programService = new();
    private readonly SporcuService _sporcuService = new();

    private readonly DataGridView _dgvAntrenor = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly DataGridView _dgvProgram = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    private readonly TextBox _txtAdSoyad = new() { PlaceholderText = "Ad Soyad", Width = 150 };
    private readonly TextBox _txtBrans = new() { PlaceholderText = "Uzmanlik Bransi", Width = 140 };
    private readonly CheckBox _chkAktif = new() { Text = "Aktif", Checked = true, AutoSize = true };
    private readonly TextBox _txtAraBrans = new() { PlaceholderText = "Brans ara...", Width = 120 };

    private readonly TextBox _txtProgramAdi = new() { PlaceholderText = "Program Adi", Width = 150 };
    private readonly TextBox _txtHedef = new() { PlaceholderText = "Hedef", Width = 140 };
    private readonly ComboBox _cmbSporcu = new() { Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbAntrenor = new() { Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };

    private int? _seciliAntrenorId;
    private int? _seciliProgramId;

    public AntrenorProgramForm()
    {
        InitializeComponent();
        Text = "Antrenor ve Program Yonetimi";
        Size = new Size(1080, 680);
        EkranKur();
        Load += (_, _) => VerileriYukle();
    }

    private void EkranKur()
    {
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 310 };
        Controls.Add(split);

        var pnlAntrenorTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6) };
        var btnAntEkle = new Button { Text = "Antrenor Ekle", AutoSize = true };
        var btnAntGuncelle = new Button { Text = "Guncelle", AutoSize = true };
        var btnAntPasif = new Button { Text = "Pasife Al", AutoSize = true };
        var btnAra = new Button { Text = "Ara", AutoSize = true };
        var btnYenile = new Button { Text = "Yenile", AutoSize = true };

        btnAntEkle.Click += (_, _) => AntrenorEkle();
        btnAntGuncelle.Click += (_, _) => AntrenorGuncelle();
        btnAntPasif.Click += (_, _) => AntrenorPasifeAl();
        btnAra.Click += (_, _) => AntrenorListele(_txtAraBrans.Text);
        btnYenile.Click += (_, _) => VerileriYukle();

        pnlAntrenorTop.Controls.AddRange(new Control[]
        {
            _txtAdSoyad, _txtBrans, _chkAktif, btnAntEkle, btnAntGuncelle, btnAntPasif, _txtAraBrans, btnAra, btnYenile
        });

        _dgvAntrenor.SelectionChanged += (_, _) => AntrenorSecildi();
        split.Panel1.Controls.Add(_dgvAntrenor);
        split.Panel1.Controls.Add(pnlAntrenorTop);

        var pnlProgramTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6) };
        var btnPrgEkle = new Button { Text = "Program Ekle", AutoSize = true };
        var btnPrgGuncelle = new Button { Text = "Program Guncelle", AutoSize = true };
        var btnPrgPasif = new Button { Text = "Program Pasife Al", AutoSize = true };

        btnPrgEkle.Click += (_, _) => ProgramEkle();
        btnPrgGuncelle.Click += (_, _) => ProgramGuncelle();
        btnPrgPasif.Click += (_, _) => ProgramPasifeAl();

        pnlProgramTop.Controls.AddRange(new Control[]
        {
            _txtProgramAdi, _txtHedef, _cmbSporcu, _cmbAntrenor, btnPrgEkle, btnPrgGuncelle, btnPrgPasif
        });

        _dgvProgram.SelectionChanged += (_, _) => ProgramSecildi();
        split.Panel2.Controls.Add(_dgvProgram);
        split.Panel2.Controls.Add(pnlProgramTop);
    }

    private void VerileriYukle()
    {
        try
        {
            AntrenorListele();
            ProgramListele();
            CombosDoldur();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void AntrenorListele(string? brans = null)
    {
        _dgvAntrenor.DataSource = _antrenorService.Listele(brans);
    }

    private void ProgramListele()
    {
        _dgvProgram.DataSource = _programService.Listele();
    }

    private void CombosDoldur()
    {
        var sporcular = _sporcuService.Listele();
        _cmbSporcu.DataSource = null;
        _cmbSporcu.DataSource = sporcular;
        _cmbSporcu.DisplayMember = "AdSoyad";
        _cmbSporcu.ValueMember = "Id";

        var antrenorler = _antrenorService.Listele();
        _cmbAntrenor.DataSource = null;
        _cmbAntrenor.DataSource = antrenorler;
        _cmbAntrenor.DisplayMember = "AdSoyad";
        _cmbAntrenor.ValueMember = "Id";
    }

    private void AntrenorSecildi()
    {
        if (_dgvAntrenor.CurrentRow?.DataBoundItem is not Antrenor a) return;
        _seciliAntrenorId = a.Id;
        _txtAdSoyad.Text = a.AdSoyad;
        _txtBrans.Text = a.UzmanlikBransi;
        _chkAktif.Checked = a.AktifMi;
    }

    private void ProgramSecildi()
    {
        if (_dgvProgram.CurrentRow?.DataBoundItem is not AntrenmanProgrami p) return;
        _seciliProgramId = p.Id;
        _txtProgramAdi.Text = p.ProgramAdi;
        _txtHedef.Text = p.Hedef;
        _cmbSporcu.SelectedValue = p.SporcuId;
        _cmbAntrenor.SelectedValue = p.AntrenorId;
    }

    private void AntrenorEkle()
    {
        try
        {
            _antrenorService.Ekle(new Antrenor
            {
                AdSoyad = _txtAdSoyad.Text.Trim(),
                UzmanlikBransi = _txtBrans.Text.Trim(),
                AktifMi = _chkAktif.Checked
            });
            AntrenorListele();
            CombosDoldur();
            MessageBox.Show("Antrenor eklendi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AntrenorGuncelle()
    {
        if (_seciliAntrenorId is null) return;
        try
        {
            _antrenorService.Guncelle(new Antrenor
            {
                Id = _seciliAntrenorId.Value,
                AdSoyad = _txtAdSoyad.Text.Trim(),
                UzmanlikBransi = _txtBrans.Text.Trim(),
                AktifMi = _chkAktif.Checked
            });
            AntrenorListele();
            CombosDoldur();
            MessageBox.Show("Antrenor guncellendi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AntrenorPasifeAl()
    {
        if (_seciliAntrenorId is null) return;
        try
        {
            _antrenorService.PasifeAl(_seciliAntrenorId.Value);
            AntrenorListele();
            CombosDoldur();
            MessageBox.Show("Antrenor pasife alindi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ProgramEkle()
    {
        try
        {
            _programService.Ekle(new AntrenmanProgrami
            {
                ProgramAdi = _txtProgramAdi.Text.Trim(),
                Hedef = _txtHedef.Text.Trim(),
                SporcuId = _cmbSporcu.SelectedValue is int sId ? sId : 0,
                AntrenorId = _cmbAntrenor.SelectedValue is int aId ? aId : 0
            });
            ProgramListele();
            MessageBox.Show("Program eklendi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ProgramGuncelle()
    {
        if (_seciliProgramId is null) return;
        try
        {
            _programService.Guncelle(new AntrenmanProgrami
            {
                Id = _seciliProgramId.Value,
                ProgramAdi = _txtProgramAdi.Text.Trim(),
                Hedef = _txtHedef.Text.Trim(),
                SporcuId = _cmbSporcu.SelectedValue is int sId ? sId : 0,
                AntrenorId = _cmbAntrenor.SelectedValue is int aId ? aId : 0,
                AktifMi = true
            });
            ProgramListele();
            MessageBox.Show("Program guncellendi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ProgramPasifeAl()
    {
        if (_seciliProgramId is null) return;
        try
        {
            _programService.PasifeAl(_seciliProgramId.Value);
            ProgramListele();
            MessageBox.Show("Program pasife alindi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}