using SporcuTakip.BLL;
using SporcuTakip.Entities;
using static SporcuTakip.UI.AntrenmanArayuzu;

namespace SporcuTakip.UI;

public partial class AntrenorProgramForm : Form
{
    private readonly AntrenorService _antrenorService = new();
    private readonly AntrenmanProgramiService _programService = new();
    private readonly SporcuService _sporcuService = new();

    private readonly Button _antrenorSekmesi = Dugme("Antrenörler");
    private readonly Button _programSekmesi = Dugme("Programlar");
    private readonly Label _baslik = Etiket("", 14, true);
    private readonly Label _sayac = Etiket("", 12, true);
    private readonly Label _mesaj = Etiket("");
    private readonly Button _kaydet = Dugme("", true);
    private readonly Button _yeni = Dugme("");
    private readonly Button _pasif = Dugme("Pasife al");
    private readonly DataGridView _tablo = Tablo();

    private readonly TextBox _txtAdSoyad = new() { MaxLength = 100 };
    private readonly TextBox _txtBrans = new() { MaxLength = 80 };
    private readonly CheckBox _chkAktif = new() { Text = "Aktif antrenör", Checked = true, Dock = DockStyle.Fill };
    private readonly TextBox _txtAraBrans = new() { PlaceholderText = "Branş ara…", AccessibleName = "Branş ara" };
    private readonly Button _ara = Dugme("Ara");
    private readonly Label _bransEtiketi = Etiket("Branş");
    private readonly TextBox _txtProgramAdi = new() { MaxLength = 120 };
    private readonly TextBox _txtHedef = new() { MaxLength = 255 };
    private readonly ComboBox _cmbSporcu = ListeKutusu();
    private readonly ComboBox _cmbAntrenor = ListeKutusu();
    private readonly TableLayoutPanel _antrenorAlanlari = Duzen(new[] { -100 }, new[] { 66, 66, 38, -100 });
    private readonly TableLayoutPanel _programAlanlari = Duzen(new[] { -100 }, new[] { 62, 62, 62, 62 });

    private bool _programModu;
    private bool _yukleniyor;
    private int? _seciliId;
    private List<Antrenor> _antrenorler = new();
    private List<AntrenmanProgrami> _programlar = new();
    private Dictionary<int, string> _sporcuAdlari = new();
    private Dictionary<int, string> _antrenorAdlari = new();

    public AntrenorProgramForm()
    {
        SuspendLayout();
        InitializeComponent();
        EkranKur();
        ResumeLayout(true);
        Load += (_, _) => SekmeAc(false);
    }

    private void EkranKur()
    {
        var ekran = Duzen(new[] { -100 }, new[] { 62, -100, 44 });
        ekran.Controls.Add(UstBant("Antrenör ve program yönetimi", _antrenorSekmesi, _programSekmesi), 0, 0);
        var govde = Duzen(new[] { 302, -100 }, new[] { -100 });
        govde.Padding = new Padding(18, 16, 18, 0);
        ekran.Controls.Add(govde, 0, 1);
        _mesaj.Margin = new Padding(22, 0, 16, 0);
        ekran.Controls.Add(_mesaj, 0, 2);

        var editor = Duzen(new[] { -100 }, new[] { 46, -100, 46, 44 });
        editor.BackColor = Color.White;
        editor.Padding = new Padding(14, 6, 14, 14);
        editor.Margin = new Padding(0, 0, 14, 0);
        _baslik.Margin = new Padding(4, 0, 0, 0);
        editor.Controls.Add(_baslik, 0, 0);
        _antrenorAlanlari.Controls.Add(Alan("Ad soyad", _txtAdSoyad), 0, 0);
        _antrenorAlanlari.Controls.Add(Alan("Uzmanlık branşı", _txtBrans), 0, 1);
        _antrenorAlanlari.Controls.Add(_chkAktif, 0, 2);
        _programAlanlari.Controls.Add(Alan("Program adı", _txtProgramAdi), 0, 0);
        _programAlanlari.Controls.Add(Alan("Hedef", _txtHedef), 0, 1);
        _programAlanlari.Controls.Add(Alan("Sporcu", _cmbSporcu), 0, 2);
        _programAlanlari.Controls.Add(Alan("Antrenör", _cmbAntrenor), 0, 3);
        var alanlar = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        alanlar.Controls.AddRange(new Control[] { _antrenorAlanlari, _programAlanlari });
        editor.Controls.Add(alanlar, 0, 1);
        editor.Controls.Add(_kaydet, 0, 2);
        var islemler = Duzen(new[] { -55, -45 }, new[] { -100 });
        islemler.Controls.Add(_yeni, 0, 0);
        islemler.Controls.Add(_pasif, 1, 0);
        _pasif.ForeColor = Color.Firebrick;
        editor.Controls.Add(islemler, 0, 3);
        govde.Controls.Add(editor, 0, 0);

        var liste = Duzen(new[] { -100 }, new[] { 62, -100 });
        liste.BackColor = Color.White;
        var araclar = Duzen(new[] { -100, 60, 152, 76, 100 }, new[] { -100 });
        araclar.Padding = new Padding(16, 10, 10, 10);
        araclar.Controls.Add(_sayac, 0, 0);
        _txtAraBrans.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        araclar.Controls.Add(_bransEtiketi, 1, 0);
        araclar.Controls.Add(_txtAraBrans, 2, 0);
        araclar.Controls.Add(_ara, 3, 0);
        var yenile = Dugme("Yenile");
        araclar.Controls.Add(yenile, 4, 0);
        liste.Controls.Add(araclar, 0, 0);
        liste.Controls.Add(_tablo, 0, 1);
        govde.Controls.Add(liste, 1, 0);
        Controls.Add(ekran);

        _antrenorSekmesi.Click += (_, _) => { if (_programModu) SekmeAc(false); };
        _programSekmesi.Click += (_, _) => { if (!_programModu) SekmeAc(true); };
        _tablo.CurrentCellChanged += (_, _) => SatirSecildi();
        _tablo.CellFormatting += HucreyiBicimlendir;
        _kaydet.Click += (_, _) => Kaydet();
        _yeni.Click += (_, _) => { YeniKayit(); Bildir(_mesaj, "Yeni kayıt için alanları doldur."); };
        _pasif.Click += (_, _) => PasifeAl();
        _ara.Click += (_, _) => VerileriYukle(arama: true);
        _txtAraBrans.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            _ara.PerformClick();
        };
        yenile.Click += (_, _) => VerileriYukle("Liste yenilendi.", _seciliId);
    }

    private void SekmeAc(bool program)
    {
        _programModu = program;
        _antrenorSekmesi.BackColor = program ? Acik : Nane;
        _programSekmesi.BackColor = program ? Nane : Acik;
        _antrenorSekmesi.ForeColor = program ? Soluk : Yesil;
        _programSekmesi.ForeColor = program ? Yesil : Soluk;
        _programAlanlari.Visible = program;
        _antrenorAlanlari.Visible = _bransEtiketi.Visible = _ara.Visible = _txtAraBrans.Visible = !program;
        _tablo.DataSource = null;
        _tablo.Columns.Clear();
        Sutun(_tablo, "Id", "No", 48);
        if (program)
        {
            Sutun(_tablo, "ProgramAdi", "Program", 145);
            Sutun(_tablo, "Hedef", "Hedef", 134);
            Sutun(_tablo, "SporcuId", "Sporcu", 125);
            Sutun(_tablo, "AntrenorId", "Antrenör", 125);
        }
        else
        {
            Sutun(_tablo, "AdSoyad", "Ad soyad", 200);
            Sutun(_tablo, "UzmanlikBransi", "Uzmanlık branşı", 192);
        }
        Sutun(_tablo, "AktifMi", "Durum", 85);
        VerileriYukle(program
            ? "Yeni program için sporcu ve antrenör seç. Düzenlemek için listeden bir program seç."
            : "Yeni antrenör için ad soyad ve branş gir. Düzenlemek için listeden bir antrenör seç.");
    }

    private void HucreyiBicimlendir(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
        if (e.Value is bool aktif)
        {
            e.Value = aktif ? "Aktif" : "Pasif";
            e.CellStyle!.ForeColor = aktif ? Yesil : Color.Firebrick;
            e.FormattingApplied = true;
        }
        else if (e.Value is int id && _tablo.Columns[e.ColumnIndex].Name is "SporcuId" or "AntrenorId")
        {
            var adlar = _tablo.Columns[e.ColumnIndex].Name == "SporcuId" ? _sporcuAdlari : _antrenorAdlari;
            e.Value = adlar.GetValueOrDefault(id, $"Kayıt #{id}");
            e.FormattingApplied = true;
        }
    }

    private void VerileriYukle(string mesaj = "", int? korunanId = null, bool arama = false, bool kayitSonrasi = false)
    {
        _yukleniyor = true;
        try
        {
            if (!arama) _txtAraBrans.Clear();
            _antrenorler = _antrenorService.Listele(_txtAraBrans.Text);
            if (_programModu)
            {
                var sporcular = _sporcuService.Listele();
                _sporcuAdlari = sporcular.ToDictionary(s => s.Id, s => s.AdSoyad);
                _antrenorAdlari = _antrenorler.ToDictionary(a => a.Id, a => a.AdSoyad);
                _cmbSporcu.DisplayMember = _cmbAntrenor.DisplayMember = "Value";
                _cmbSporcu.ValueMember = _cmbAntrenor.ValueMember = "Key";
                _cmbSporcu.DataSource = _sporcuAdlari.Prepend(new KeyValuePair<int, string>(0, "Sporcu seç")).ToList();
                var secenekler = _antrenorler.Select(a => new KeyValuePair<int, string>(a.Id,
                    a.AktifMi ? a.AdSoyad : a.AdSoyad + " (pasif)"));
                _cmbAntrenor.DataSource = secenekler.Prepend(new KeyValuePair<int, string>(0, "Antrenör seç")).ToList();
                _programlar = _programService.Listele();
                _tablo.DataSource = _programlar;
            }
            else _tablo.DataSource = _antrenorler;

            _sayac.Text = $"{_tablo.RowCount} " + (_programModu ? "program" : "antrenör");
            YeniKayit();
            _kaydet.Enabled = true;
            int sira = _programModu ? _programlar.FindIndex(p => p.Id == korunanId)
                                    : _antrenorler.FindIndex(a => a.Id == korunanId);
            if (sira >= 0) _tablo.CurrentCell = _tablo.Rows[sira].Cells[0];
            if (arama) mesaj = _tablo.RowCount == 0 ? "Bu branşta antrenör bulunamadı." : "Yenile düğmesi tüm antrenörleri gösterir.";
            Bildir(_mesaj, mesaj);
        }
        catch (Exception hata)
        {
            YeniKayit();
            _tablo.DataSource = null;
            _sayac.Text = "Liste alınamadı";
            _kaydet.Enabled = false;
            string bilgi = kayitSonrasi ? mesaj + " " : "";
            Bildir(_mesaj, bilgi + "Liste yenilenemedi. " + HataMesaji.Acikla(hata), true);
        }
        finally { _yukleniyor = false; }
        SatirSecildi();
    }

    private void YeniKayit()
    {
        _seciliId = null;
        _tablo.CurrentCell = null;
        _tablo.ClearSelection();
        _txtAdSoyad.Clear();
        _txtBrans.Clear();
        _chkAktif.Checked = true;
        _txtProgramAdi.Clear();
        _txtHedef.Clear();
        if (_cmbSporcu.Items.Count > 0) _cmbSporcu.SelectedIndex = 0;
        if (_cmbAntrenor.Items.Count > 0) _cmbAntrenor.SelectedIndex = 0;
        _baslik.Text = _programModu ? "Yeni program" : "Yeni antrenör";
        _kaydet.Text = _programModu ? "Program ekle" : "Antrenör ekle";
        _yeni.Text = "Temizle";
        _pasif.Enabled = false;
    }

    private void SatirSecildi()
    {
        if (_yukleniyor || _tablo.CurrentRow == null) return;
        if (_tablo.CurrentRow.Cells["Id"].Value is int id && id == _seciliId) return;
        if (_tablo.CurrentRow.DataBoundItem is Antrenor a)
        {
            _seciliId = a.Id;
            _txtAdSoyad.Text = a.AdSoyad;
            _txtBrans.Text = a.UzmanlikBransi;
            _chkAktif.Checked = a.AktifMi;
            _pasif.Enabled = a.AktifMi;
        }
        else if (_tablo.CurrentRow.DataBoundItem is AntrenmanProgrami p)
        {
            _seciliId = p.Id;
            _txtProgramAdi.Text = p.ProgramAdi;
            _txtHedef.Text = p.Hedef;
            _cmbSporcu.SelectedValue = p.SporcuId;
            _cmbAntrenor.SelectedValue = p.AntrenorId;
            _pasif.Enabled = p.AktifMi;
        }
        else return;
        _baslik.Text = (_programModu ? "Program" : "Antrenör") + $" düzenle  #{_seciliId}";
        _kaydet.Text = "Değişiklikleri kaydet";
        _yeni.Text = _programModu ? "Yeni program" : "Yeni antrenör";
    }

    private void Kaydet()
    {
        try
        {
            string ad;
            if (_programModu)
            {
                var p = new AntrenmanProgrami
                {
                    Id = _seciliId ?? 0, ProgramAdi = _txtProgramAdi.Text.Trim(), Hedef = _txtHedef.Text.Trim(),
                    SporcuId = _cmbSporcu.SelectedValue is int s ? s : 0,
                    AntrenorId = _cmbAntrenor.SelectedValue is int a ? a : 0
                };
                if (_seciliId.HasValue) _programService.Guncelle(p);
                else _programService.Ekle(p);
                ad = $"{p.ProgramAdi} ({_cmbSporcu.Text} • {_cmbAntrenor.Text})";
            }
            else
            {
                var antrenor = new Antrenor
                {
                    Id = _seciliId ?? 0, AdSoyad = _txtAdSoyad.Text.Trim(),
                    UzmanlikBransi = _txtBrans.Text.Trim(), AktifMi = _chkAktif.Checked
                };
                ad = $"{antrenor.AdSoyad} ({antrenor.UzmanlikBransi})";
                if (antrenor.AdSoyad.Length == 0 || antrenor.UzmanlikBransi.Length == 0)
                    throw new ArgumentException("Ad soyad ve uzmanlık branşını doldur.");
                if (_seciliId.HasValue) _antrenorService.Guncelle(antrenor);
                else
                {
                    // Aynı isimde iki farklı kişi olabilir. İkinci kaydı sessizce oluşturma.
                    bool ayniKayit = _antrenorService.Listele().Any(a =>
                        a.AdSoyad.Equals(antrenor.AdSoyad, StringComparison.CurrentCultureIgnoreCase) &&
                        a.UzmanlikBransi.Equals(antrenor.UzmanlikBransi, StringComparison.CurrentCultureIgnoreCase));
                    if (ayniKayit && !Onayla(this, $"{ad} zaten kayıtlı. Aynı bilgilerle ikinci bir kişi eklensin mi?")) return;
                    _antrenorService.Ekle(antrenor);
                }
            }
            string sonuc = _seciliId.HasValue ? "güncellendi" : "eklendi";
            VerileriYukle($"{ad} {sonuc}.", _seciliId, kayitSonrasi: true);
        }
        catch (Exception hata) { Bildir(_mesaj, HataMesaji.Acikla(hata), true); }
    }

    private void PasifeAl()
    {
        if (_seciliId is not int id || _tablo.CurrentRow == null) return;
        string ad = _tablo.CurrentRow.DataBoundItem is AntrenmanProgrami p ? p.ProgramAdi
                    : ((Antrenor)_tablo.CurrentRow.DataBoundItem!).AdSoyad;
        if (!Onayla(this, $"{ad} pasife alınsın mı?")) return;
        try
        {
            if (_programModu) _programService.PasifeAl(id);
            else _antrenorService.PasifeAl(id);
            VerileriYukle($"{ad} pasife alındı.", id, kayitSonrasi: true);
        }
        catch (Exception hata) { Bildir(_mesaj, HataMesaji.Acikla(hata), true); }
    }
}
