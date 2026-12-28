namespace SporcuTakip.UI;

partial class AntrenmanPlanlamaForm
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
        lblBilgi = new Label();
        SuspendLayout();
        // lblBaslik
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(20, 41, 65);
        lblBaslik.Location = new Point(26, 19);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(820, 48);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Antrenman planlama";
        // lblBilgi
        lblBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblBilgi.Font = new Font("Segoe UI", 11F);
        lblBilgi.ForeColor = Color.FromArgb(70, 94, 117);
        lblBilgi.Location = new Point(28, 75);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(770, 32);
        lblBilgi.TabIndex = 1;
        lblBilgi.Text = "Bu ekran henüz geliştirme aşamasında.";
        // AntrenmanPlanlamaForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(242, 246, 250);
        ClientSize = new Size(940, 530);
        Controls.Add(lblBaslik);
        Controls.Add(lblBilgi);
        MinimumSize = new Size(956, 569);
        Name = "AntrenmanPlanlamaForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Antrenman planlama";
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblBaslik;
    private Label lblBilgi;
}
