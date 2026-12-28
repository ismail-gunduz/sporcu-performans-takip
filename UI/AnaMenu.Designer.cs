namespace SporcuTakip.UI;

partial class AnaMenu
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
        lblUst = new Label();
        lblBaslik = new Label();
        lblOrnek = new Label();
        btnOrnek = new Button();
        pnlSol = new Panel();
        lblMenu = new Label();
        btnSporcu = new Button();
        btnProgram = new Button();
        btnOturum = new Button();
        btnPerformans = new Button();
        lblAlt = new Label();
        lblDurum = new Label();
        btnBaglanti = new Button();
        pnlSol.SuspendLayout();
        SuspendLayout();
        // lblUst
        lblUst.TextAlign = ContentAlignment.MiddleLeft;
        lblUst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUst.ForeColor = Color.FromArgb(207, 247, 235);
        lblUst.BackColor = Color.FromArgb(20, 41, 65);
        lblUst.Location = new Point(30, 37);
        lblUst.Name = "lblUst";
        lblUst.Size = new Size(252, 24);
        lblUst.TabIndex = 0;
        lblUst.Text = "ANTRENMAN   /   PERFORMANS";
        // lblBaslik
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblBaslik.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(255, 255, 255);
        lblBaslik.BackColor = Color.FromArgb(20, 41, 65);
        lblBaslik.Location = new Point(27, 74);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(260, 106);
        lblBaslik.TabIndex = 1;
        lblBaslik.Text = "Sporcu takip\r\nsistemi";
        // lblOrnek
        lblOrnek.TextAlign = ContentAlignment.MiddleLeft;
        lblOrnek.Font = new Font("Segoe UI", 11F);
        lblOrnek.ForeColor = Color.FromArgb(211, 226, 238);
        lblOrnek.BackColor = Color.FromArgb(20, 41, 65);
        lblOrnek.Location = new Point(31, 298);
        lblOrnek.Name = "lblOrnek";
        lblOrnek.Size = new Size(234, 60);
        lblOrnek.TabIndex = 2;
        lblOrnek.Text = "Veritabanı olmadan sporcu ekranını inceleyebilirsin.";
        // btnOrnek
        btnOrnek.FlatStyle = FlatStyle.Flat;
        btnOrnek.FlatAppearance.BorderSize = 0;
        btnOrnek.UseVisualStyleBackColor = false;
        btnOrnek.Cursor = Cursors.Hand;
        btnOrnek.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOrnek.ForeColor = Color.FromArgb(20, 41, 65);
        btnOrnek.BackColor = Color.FromArgb(207, 247, 235);
        btnOrnek.Location = new Point(32, 373);
        btnOrnek.Name = "btnOrnek";
        btnOrnek.Size = new Size(232, 48);
        btnOrnek.TabIndex = 3;
        btnOrnek.Text = "Örneklerle dene";
        btnOrnek.Click += btnOrnek_Click;
        // pnlSol
        pnlSol.Font = new Font("Segoe UI", 9F);
        pnlSol.ForeColor = Color.FromArgb(255, 255, 255);
        pnlSol.BackColor = Color.FromArgb(20, 41, 65);
        pnlSol.Location = new Point(0, 0);
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new Size(299, 480);
        pnlSol.TabIndex = 4;
        // lblMenu
        lblMenu.TextAlign = ContentAlignment.MiddleLeft;
        lblMenu.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblMenu.ForeColor = Color.FromArgb(20, 41, 65);
        lblMenu.Location = new Point(332, 27);
        lblMenu.Name = "lblMenu";
        lblMenu.Size = new Size(444, 42);
        lblMenu.TabIndex = 5;
        lblMenu.Text = "Ana menü";
        // btnSporcu
        btnSporcu.FlatStyle = FlatStyle.Flat;
        btnSporcu.FlatAppearance.BorderSize = 0;
        btnSporcu.UseVisualStyleBackColor = false;
        btnSporcu.Cursor = Cursors.Hand;
        btnSporcu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSporcu.ForeColor = Color.FromArgb(255, 255, 255);
        btnSporcu.BackColor = Color.FromArgb(0, 111, 102);
        btnSporcu.Location = new Point(336, 86);
        btnSporcu.Name = "btnSporcu";
        btnSporcu.Size = new Size(478, 50);
        btnSporcu.TabIndex = 6;
        btnSporcu.Text = "Sporcular";
        btnSporcu.Click += btnSporcu_Click;
        // btnProgram
        btnProgram.FlatStyle = FlatStyle.Flat;
        btnProgram.FlatAppearance.BorderSize = 0;
        btnProgram.UseVisualStyleBackColor = false;
        btnProgram.Cursor = Cursors.Hand;
        btnProgram.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnProgram.ForeColor = Color.FromArgb(20, 41, 65);
        btnProgram.BackColor = Color.FromArgb(255, 255, 255);
        btnProgram.Location = new Point(336, 146);
        btnProgram.Name = "btnProgram";
        btnProgram.Size = new Size(478, 50);
        btnProgram.TabIndex = 7;
        btnProgram.Text = "Antrenörler ve programlar";
        btnProgram.Click += btnProgram_Click;
        // btnOturum
        btnOturum.FlatStyle = FlatStyle.Flat;
        btnOturum.FlatAppearance.BorderSize = 0;
        btnOturum.UseVisualStyleBackColor = false;
        btnOturum.Cursor = Cursors.Hand;
        btnOturum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOturum.ForeColor = Color.FromArgb(20, 41, 65);
        btnOturum.BackColor = Color.FromArgb(255, 255, 255);
        btnOturum.Location = new Point(336, 206);
        btnOturum.Name = "btnOturum";
        btnOturum.Size = new Size(478, 50);
        btnOturum.TabIndex = 8;
        btnOturum.Text = "Oturum planlama";
        btnOturum.Click += btnOturum_Click;
        // btnPerformans
        btnPerformans.FlatStyle = FlatStyle.Flat;
        btnPerformans.FlatAppearance.BorderSize = 0;
        btnPerformans.UseVisualStyleBackColor = false;
        btnPerformans.Cursor = Cursors.Hand;
        btnPerformans.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPerformans.ForeColor = Color.FromArgb(20, 41, 65);
        btnPerformans.BackColor = Color.FromArgb(255, 255, 255);
        btnPerformans.Location = new Point(336, 266);
        btnPerformans.Name = "btnPerformans";
        btnPerformans.Size = new Size(478, 50);
        btnPerformans.TabIndex = 9;
        btnPerformans.Text = "Performans ölçümleri";
        btnPerformans.Click += btnPerformans_Click;
        // lblAlt
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;
        lblAlt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAlt.ForeColor = Color.FromArgb(70, 94, 117);
        lblAlt.Location = new Point(334, 344);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(246, 26);
        lblAlt.TabIndex = 10;
        lblAlt.Text = "OKUL VERİTABANI";
        // lblDurum
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Font = new Font("Segoe UI", 10F);
        lblDurum.ForeColor = Color.FromArgb(70, 94, 117);
        lblDurum.Location = new Point(334, 371);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(292, 82);
        lblDurum.TabIndex = 11;
        lblDurum.Text = "Bağlantı henüz sınanmadı.";
        // btnBaglanti
        btnBaglanti.FlatStyle = FlatStyle.Flat;
        btnBaglanti.FlatAppearance.BorderSize = 0;
        btnBaglanti.UseVisualStyleBackColor = false;
        btnBaglanti.Cursor = Cursors.Hand;
        btnBaglanti.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBaglanti.ForeColor = Color.FromArgb(20, 41, 65);
        btnBaglanti.BackColor = Color.FromArgb(224, 234, 242);
        btnBaglanti.Location = new Point(636, 382);
        btnBaglanti.Name = "btnBaglanti";
        btnBaglanti.Size = new Size(178, 44);
        btnBaglanti.TabIndex = 12;
        btnBaglanti.Text = "Bağlantıyı sına";
        btnBaglanti.Click += btnBaglanti_Click;
        // AnaMenu
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(242, 246, 250);
        ClientSize = new Size(850, 480);
        pnlSol.Controls.Add(lblUst);
        pnlSol.Controls.Add(lblBaslik);
        pnlSol.Controls.Add(lblOrnek);
        pnlSol.Controls.Add(btnOrnek);
        Controls.Add(pnlSol);
        Controls.Add(lblMenu);
        Controls.Add(btnSporcu);
        Controls.Add(btnProgram);
        Controls.Add(btnOturum);
        Controls.Add(btnPerformans);
        Controls.Add(lblAlt);
        Controls.Add(lblDurum);
        Controls.Add(btnBaglanti);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AnaMenu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sporcu Antrenman ve Performans Takip Sistemi";
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblUst;
    private Label lblBaslik;
    private Label lblOrnek;
    private Button btnOrnek;
    private Panel pnlSol;
    private Label lblMenu;
    private Button btnSporcu;
    private Button btnProgram;
    private Button btnOturum;
    private Button btnPerformans;
    private Label lblAlt;
    private Label lblDurum;
    private Button btnBaglanti;
}
