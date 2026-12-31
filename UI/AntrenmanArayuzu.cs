namespace SporcuTakip.UI;

// İki yönetim ekranında ana menü ve Sporcular ekranıyla aynı renkleri kullan.
internal static class AntrenmanArayuzu
{
    internal static readonly Color Lacivert = Color.FromArgb(20, 41, 65);
    internal static readonly Color Yesil = Color.FromArgb(0, 111, 102);
    internal static readonly Color Nane = Color.FromArgb(207, 247, 235);
    internal static readonly Color Soluk = Color.FromArgb(70, 94, 117);
    internal static readonly Color Acik = Color.FromArgb(228, 237, 244);
    internal static readonly Color Zemin = Color.FromArgb(242, 246, 250);

    // Pozitif değerler sabit ölçü, negatif değerler kalan alanın yüzdesi.
    internal static TableLayoutPanel Duzen(int[] sutunlar, int[] satirlar)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            ColumnCount = sutunlar.Length, RowCount = satirlar.Length
        };
        foreach (int deger in sutunlar)
            panel.ColumnStyles.Add(new ColumnStyle(deger < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(deger)));
        foreach (int deger in satirlar)
            panel.RowStyles.Add(new RowStyle(deger < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(deger)));
        return panel;
    }

    internal static Label Etiket(string metin, float punto = 10, bool kalin = false) => new()
    {
        Text = metin, Dock = DockStyle.Fill, AutoEllipsis = true, Margin = Padding.Empty,
        Font = new Font("Segoe UI", punto, kalin ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = kalin ? Lacivert : Soluk, TextAlign = ContentAlignment.MiddleLeft
    };

    internal static Button Dugme(string metin, bool birincil = false)
    {
        var b = new Button
        {
            Text = metin, AutoSize = false, Dock = DockStyle.Fill, Margin = new Padding(4, 2, 4, 2),
            Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            BackColor = birincil ? Yesil : Acik, ForeColor = birincil ? Color.White : Lacivert
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    internal static TableLayoutPanel UstBant(string baslik, params Button[] sekmeler)
    {
        var bant = Duzen(new[] { -100 }.Concat(sekmeler.Select(_ => 155)).ToArray(), new[] { -100 });
        bant.BackColor = Lacivert;
        bant.Padding = new Padding(22, 10, 16, 10);
        var yazi = Etiket(baslik, 16, true);
        yazi.ForeColor = Color.White;
        bant.Controls.Add(yazi, 0, 0);
        for (int i = 0; i < sekmeler.Length; i++) bant.Controls.Add(sekmeler[i], i + 1, 0);
        return bant;
    }

    internal static ComboBox ListeKutusu() => new() { DropDownStyle = ComboBoxStyle.DropDownList };

    internal static TableLayoutPanel Alan(string ad, Control girdi)
    {
        var panel = Duzen(new[] { -100 }, new[] { 23, -100 });
        panel.Margin = new Padding(4, 0, 8, 0);
        panel.Controls.Add(Etiket(ad, 9.5F), 0, 0);
        girdi.AccessibleName = ad;
        girdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        girdi.Margin = new Padding(0, 2, 0, 0);
        panel.Controls.Add(girdi, 0, 1);
        return panel;
    }

    internal static DataGridView Tablo()
    {
        var tablo = new DataGridView
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            RowHeadersVisible = false, MultiSelect = false, AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            EnableHeadersVisualStyles = false, BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, GridColor = Acik
        };
        tablo.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Lacivert, ForeColor = Color.White, SelectionBackColor = Lacivert,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Padding = new Padding(6, 8, 2, 8)
        };
        tablo.DefaultCellStyle = new DataGridViewCellStyle
        {
            ForeColor = Lacivert, BackColor = Color.White, Padding = new Padding(6, 8, 2, 8),
            SelectionBackColor = Nane, SelectionForeColor = Lacivert, WrapMode = DataGridViewTriState.True
        };
        tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        return tablo;
    }

    internal static void Sutun(DataGridView tablo, string alan, string baslik, int pay, string bicim = "")
    {
        var sutun = new DataGridViewTextBoxColumn
        {
            DataPropertyName = alan, Name = alan, HeaderText = baslik, FillWeight = pay,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        sutun.DefaultCellStyle.Format = bicim;
        tablo.Columns.Add(sutun);
    }

    internal static void Bildir(Label etiket, string metin, bool hata = false)
    {
        etiket.Text = metin;
        etiket.ForeColor = hata ? Color.Firebrick : Yesil;
    }

    internal static bool Onayla(Form sahibi, string mesaj) =>
        MessageBox.Show(sahibi, mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
