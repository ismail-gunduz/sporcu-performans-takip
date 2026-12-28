namespace SporcuTakip.UI;

partial class SporcuForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblKaynak = new Label();
        lblForm = new Label();
        lblAd = new Label();
        txtAd = new TextBox();
        lblTarih = new Label();
        dtDogum = new DateTimePicker();
        lblBrans = new Label();
        txtBrans = new TextBox();
        lblBoy = new Label();
        lblKilo = new Label();
        txtBoy = new TextBox();
        txtKilo = new TextBox();
        lblDurum = new Label();
        cmbDurum = new ComboBox();
        btnKaydet = new Button();
        btnYeni = new Button();
        btnPasif = new Button();
        pnlEditor = new Panel();
        lblArama = new Label();
        txtAra = new TextBox();
        lblFiltre = new Label();
        cmbFiltre = new ComboBox();
        btnYenile = new Button();
        gridSporcu = new DataGridView();
        lblToplam = new Label();
        lblMesaj = new Label();
        ((System.ComponentModel.ISupportInitialize)gridSporcu).BeginInit();
        pnlEditor.SuspendLayout();
        SuspendLayout();
        // lblBaslik
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblBaslik.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(20, 41, 65);
        lblBaslik.Location = new Point(24, 12);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(225, 51);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Sporcular";
        // lblKaynak
        lblKaynak.TextAlign = ContentAlignment.MiddleLeft;
        lblKaynak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblKaynak.ForeColor = Color.FromArgb(0, 111, 102);
        lblKaynak.Location = new Point(263, 25);
        lblKaynak.Name = "lblKaynak";
        lblKaynak.Size = new Size(640, 30);
        lblKaynak.TabIndex = 1;
        lblKaynak.Text = "MySQL   /   Okul veritabanı";
        // lblForm
        lblForm.TextAlign = ContentAlignment.MiddleLeft;
        lblForm.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblForm.ForeColor = Color.FromArgb(20, 41, 65);
        lblForm.BackColor = Color.FromArgb(255, 255, 255);
        lblForm.Location = new Point(16, 11);
        lblForm.Name = "lblForm";
        lblForm.Size = new Size(250, 34);
        lblForm.TabIndex = 2;
        lblForm.Text = "Yeni sporcu";
        // lblAd
        lblAd.TextAlign = ContentAlignment.MiddleLeft;
        lblAd.Font = new Font("Segoe UI", 10F);
        lblAd.ForeColor = Color.FromArgb(70, 94, 117);
        lblAd.BackColor = Color.FromArgb(255, 255, 255);
        lblAd.Location = new Point(18, 56);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(248, 23);
        lblAd.TabIndex = 3;
        lblAd.Text = "Ad soyad";
        // txtAd
        txtAd.Font = new Font("Segoe UI", 11F);
        txtAd.ForeColor = Color.FromArgb(20, 41, 65);
        txtAd.Location = new Point(20, 83);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(246, 27);
        txtAd.TabIndex = 4;
        txtAd.MaxLength = 100;
        // lblTarih
        lblTarih.TextAlign = ContentAlignment.MiddleLeft;
        lblTarih.Font = new Font("Segoe UI", 10F);
        lblTarih.ForeColor = Color.FromArgb(70, 94, 117);
        lblTarih.BackColor = Color.FromArgb(255, 255, 255);
        lblTarih.Location = new Point(18, 121);
        lblTarih.Name = "lblTarih";
        lblTarih.Size = new Size(248, 23);
        lblTarih.TabIndex = 5;
        lblTarih.Text = "Doğum tarihi";
        // dtDogum
        dtDogum.Format = DateTimePickerFormat.Short;
        dtDogum.Font = new Font("Segoe UI", 11F);
        dtDogum.ForeColor = Color.FromArgb(20, 41, 65);
        dtDogum.Location = new Point(20, 148);
        dtDogum.Name = "dtDogum";
        dtDogum.Size = new Size(246, 27);
        dtDogum.TabIndex = 6;
        // lblBrans
        lblBrans.TextAlign = ContentAlignment.MiddleLeft;
        lblBrans.Font = new Font("Segoe UI", 10F);
        lblBrans.ForeColor = Color.FromArgb(70, 94, 117);
        lblBrans.BackColor = Color.FromArgb(255, 255, 255);
        lblBrans.Location = new Point(18, 187);
        lblBrans.Name = "lblBrans";
        lblBrans.Size = new Size(248, 23);
        lblBrans.TabIndex = 7;
        lblBrans.Text = "Branş";
        // txtBrans
        txtBrans.Font = new Font("Segoe UI", 11F);
        txtBrans.ForeColor = Color.FromArgb(20, 41, 65);
        txtBrans.Location = new Point(20, 214);
        txtBrans.Name = "txtBrans";
        txtBrans.Size = new Size(246, 27);
        txtBrans.TabIndex = 8;
        txtBrans.MaxLength = 80;
        // lblBoy
        lblBoy.TextAlign = ContentAlignment.MiddleLeft;
        lblBoy.Font = new Font("Segoe UI", 10F);
        lblBoy.ForeColor = Color.FromArgb(70, 94, 117);
        lblBoy.BackColor = Color.FromArgb(255, 255, 255);
        lblBoy.Location = new Point(18, 253);
        lblBoy.Name = "lblBoy";
        lblBoy.Size = new Size(116, 23);
        lblBoy.TabIndex = 9;
        lblBoy.Text = "Boy (cm)";
        // lblKilo
        lblKilo.TextAlign = ContentAlignment.MiddleLeft;
        lblKilo.Font = new Font("Segoe UI", 10F);
        lblKilo.ForeColor = Color.FromArgb(70, 94, 117);
        lblKilo.BackColor = Color.FromArgb(255, 255, 255);
        lblKilo.Location = new Point(152, 253);
        lblKilo.Name = "lblKilo";
        lblKilo.Size = new Size(116, 23);
        lblKilo.TabIndex = 10;
        lblKilo.Text = "Kilo (kg)";
        // txtBoy
        txtBoy.Font = new Font("Segoe UI", 11F);
        txtBoy.ForeColor = Color.FromArgb(20, 41, 65);
        txtBoy.Location = new Point(20, 279);
        txtBoy.Name = "txtBoy";
        txtBoy.Size = new Size(116, 27);
        txtBoy.TabIndex = 11;
        // txtKilo
        txtKilo.Font = new Font("Segoe UI", 11F);
        txtKilo.ForeColor = Color.FromArgb(20, 41, 65);
        txtKilo.Location = new Point(152, 279);
        txtKilo.Name = "txtKilo";
        txtKilo.Size = new Size(114, 27);
        txtKilo.TabIndex = 12;
        // lblDurum
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Font = new Font("Segoe UI", 10F);
        lblDurum.ForeColor = Color.FromArgb(70, 94, 117);
        lblDurum.BackColor = Color.FromArgb(255, 255, 255);
        lblDurum.Location = new Point(18, 317);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(246, 23);
        lblDurum.TabIndex = 13;
        lblDurum.Text = "Durum";
        // cmbDurum
        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Font = new Font("Segoe UI", 11F);
        cmbDurum.ForeColor = Color.FromArgb(20, 41, 65);
        cmbDurum.Location = new Point(20, 343);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(246, 28);
        cmbDurum.TabIndex = 14;
        // btnKaydet
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.UseVisualStyleBackColor = false;
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnKaydet.ForeColor = Color.FromArgb(255, 255, 255);
        btnKaydet.BackColor = Color.FromArgb(0, 111, 102);
        btnKaydet.Location = new Point(20, 392);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(246, 41);
        btnKaydet.TabIndex = 15;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // btnYeni
        btnYeni.FlatStyle = FlatStyle.Flat;
        btnYeni.FlatAppearance.BorderSize = 0;
        btnYeni.UseVisualStyleBackColor = false;
        btnYeni.Cursor = Cursors.Hand;
        btnYeni.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnYeni.ForeColor = Color.FromArgb(20, 41, 65);
        btnYeni.BackColor = Color.FromArgb(224, 234, 242);
        btnYeni.Location = new Point(20, 443);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(117, 37);
        btnYeni.TabIndex = 16;
        btnYeni.Text = "Yeni kayıt";
        btnYeni.Click += btnYeni_Click;
        // btnPasif
        btnPasif.FlatStyle = FlatStyle.Flat;
        btnPasif.FlatAppearance.BorderSize = 0;
        btnPasif.UseVisualStyleBackColor = false;
        btnPasif.Cursor = Cursors.Hand;
        btnPasif.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPasif.ForeColor = Color.FromArgb(161, 49, 38);
        btnPasif.BackColor = Color.FromArgb(242, 246, 250);
        btnPasif.Location = new Point(149, 443);
        btnPasif.Name = "btnPasif";
        btnPasif.Size = new Size(117, 37);
        btnPasif.TabIndex = 17;
        btnPasif.Text = "Pasife al";
        btnPasif.Click += btnPasif_Click;
        // pnlEditor
        pnlEditor.Font = new Font("Segoe UI", 9F);
        pnlEditor.ForeColor = Color.FromArgb(20, 41, 65);
        pnlEditor.BackColor = Color.FromArgb(255, 255, 255);
        pnlEditor.Location = new Point(20, 75);
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Size = new Size(287, 502);
        pnlEditor.TabIndex = 18;
        // lblArama
        lblArama.TextAlign = ContentAlignment.MiddleLeft;
        lblArama.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblArama.ForeColor = Color.FromArgb(20, 41, 65);
        lblArama.Location = new Point(327, 78);
        lblArama.Name = "lblArama";
        lblArama.Size = new Size(245, 25);
        lblArama.TabIndex = 19;
        lblArama.Text = "Ad veya branş ara";
        // txtAra
        txtAra.Font = new Font("Segoe UI", 11F);
        txtAra.ForeColor = Color.FromArgb(20, 41, 65);
        txtAra.Location = new Point(330, 109);
        txtAra.Name = "txtAra";
        txtAra.Size = new Size(275, 27);
        txtAra.TabIndex = 20;
        txtAra.TextChanged += FiltreDegisti;
        // lblFiltre
        lblFiltre.TextAlign = ContentAlignment.MiddleLeft;
        lblFiltre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFiltre.ForeColor = Color.FromArgb(20, 41, 65);
        lblFiltre.Location = new Point(616, 78);
        lblFiltre.Name = "lblFiltre";
        lblFiltre.Size = new Size(184, 25);
        lblFiltre.TabIndex = 21;
        lblFiltre.Text = "Durum filtresi";
        // cmbFiltre
        cmbFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltre.Font = new Font("Segoe UI", 11F);
        cmbFiltre.ForeColor = Color.FromArgb(20, 41, 65);
        cmbFiltre.Location = new Point(619, 109);
        cmbFiltre.Name = "cmbFiltre";
        cmbFiltre.Size = new Size(163, 28);
        cmbFiltre.TabIndex = 22;
        cmbFiltre.SelectedIndexChanged += FiltreDegisti;
        // btnYenile
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.UseVisualStyleBackColor = false;
        btnYenile.Cursor = Cursors.Hand;
        btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnYenile.ForeColor = Color.FromArgb(20, 41, 65);
        btnYenile.BackColor = Color.FromArgb(224, 234, 242);
        btnYenile.Location = new Point(798, 102);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(166, 37);
        btnYenile.TabIndex = 23;
        btnYenile.Text = "Yenile";
        btnYenile.Click += btnYenile_Click;
        // gridSporcu
        gridSporcu.ReadOnly = true;
        gridSporcu.AllowUserToAddRows = false;
        gridSporcu.AllowUserToDeleteRows = false;
        gridSporcu.RowHeadersVisible = false;
        gridSporcu.MultiSelect = false;
        gridSporcu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridSporcu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridSporcu.BorderStyle = BorderStyle.None;
        gridSporcu.BackgroundColor = Color.White;
        gridSporcu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridSporcu.GridColor = Color.FromArgb(224, 234, 242);
        gridSporcu.ColumnHeadersHeight = 38;
        gridSporcu.RowTemplate.Height = 36;
        gridSporcu.Font = new Font("Segoe UI", 10F);
        gridSporcu.ForeColor = Color.FromArgb(20, 41, 65);
        gridSporcu.Location = new Point(330, 157);
        gridSporcu.Name = "gridSporcu";
        gridSporcu.Size = new Size(634, 366);
        gridSporcu.TabIndex = 24;
        gridSporcu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        gridSporcu.CellClick += gridSporcu_CellClick;
        gridSporcu.KeyDown += gridSporcu_KeyDown;
        // lblToplam
        lblToplam.TextAlign = ContentAlignment.MiddleLeft;
        lblToplam.Font = new Font("Segoe UI", 10F);
        lblToplam.ForeColor = Color.FromArgb(70, 94, 117);
        lblToplam.Location = new Point(330, 532);
        lblToplam.Name = "lblToplam";
        lblToplam.Size = new Size(635, 42);
        lblToplam.TabIndex = 25;
        lblToplam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        // lblMesaj
        lblMesaj.TextAlign = ContentAlignment.MiddleLeft;
        lblMesaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblMesaj.ForeColor = Color.FromArgb(0, 111, 102);
        lblMesaj.Location = new Point(20, 588);
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Size = new Size(945, 42);
        lblMesaj.TabIndex = 26;
        lblMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        // SporcuForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(242, 246, 250);
        ClientSize = new Size(986, 644);
        Controls.Add(lblBaslik);
        Controls.Add(lblKaynak);
        pnlEditor.Controls.Add(lblForm);
        pnlEditor.Controls.Add(lblAd);
        pnlEditor.Controls.Add(txtAd);
        pnlEditor.Controls.Add(lblTarih);
        pnlEditor.Controls.Add(dtDogum);
        pnlEditor.Controls.Add(lblBrans);
        pnlEditor.Controls.Add(txtBrans);
        pnlEditor.Controls.Add(lblBoy);
        pnlEditor.Controls.Add(lblKilo);
        pnlEditor.Controls.Add(txtBoy);
        pnlEditor.Controls.Add(txtKilo);
        pnlEditor.Controls.Add(lblDurum);
        pnlEditor.Controls.Add(cmbDurum);
        pnlEditor.Controls.Add(btnKaydet);
        pnlEditor.Controls.Add(btnYeni);
        pnlEditor.Controls.Add(btnPasif);
        Controls.Add(pnlEditor);
        Controls.Add(lblArama);
        Controls.Add(txtAra);
        Controls.Add(lblFiltre);
        Controls.Add(cmbFiltre);
        Controls.Add(btnYenile);
        Controls.Add(gridSporcu);
        Controls.Add(lblToplam);
        Controls.Add(lblMesaj);
        MinimumSize = new Size(1002, 683);
        Name = "SporcuForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sporcu yönetimi";
        Shown += SporcuForm_Shown;
        ((System.ComponentModel.ISupportInitialize)gridSporcu).EndInit();
        pnlEditor.ResumeLayout(false);
        pnlEditor.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblBaslik;
    private Label lblKaynak;
    private Label lblForm;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblTarih;
    private DateTimePicker dtDogum;
    private Label lblBrans;
    private TextBox txtBrans;
    private Label lblBoy;
    private Label lblKilo;
    private TextBox txtBoy;
    private TextBox txtKilo;
    private Label lblDurum;
    private ComboBox cmbDurum;
    private Button btnKaydet;
    private Button btnYeni;
    private Button btnPasif;
    private Panel pnlEditor;
    private Label lblArama;
    private TextBox txtAra;
    private Label lblFiltre;
    private ComboBox cmbFiltre;
    private Button btnYenile;
    private DataGridView gridSporcu;
    private Label lblToplam;
    private Label lblMesaj;
}
