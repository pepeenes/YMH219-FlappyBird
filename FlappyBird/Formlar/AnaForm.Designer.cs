namespace FlappyBird.Formlar;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        oyunPaneli = new Kontroller.OyunPaneli();
        pnlBilgi = new Panel();
        lblKontroller = new Label();
        btnDuraklat = new Button();
        btnYeniOyun = new Button();
        grpAyarlar = new GroupBox();
        chkSes = new CheckBox();
        cmbZorluk = new ComboBox();
        lblZorluk = new Label();
        grpDurum = new GroupBox();
        lblHiz = new Label();
        lblSeviye = new Label();
        lblDurum = new Label();
        grpSkor = new GroupBox();
        lblRekor = new Label();
        lblSkor = new Label();
        lblAltBaslik = new Label();
        lblBaslik = new Label();
        tmrOyun = new System.Windows.Forms.Timer(components);
        toolTip = new ToolTip(components);
        pnlBilgi.SuspendLayout();
        grpAyarlar.SuspendLayout();
        grpDurum.SuspendLayout();
        grpSkor.SuspendLayout();
        SuspendLayout();
        // 
        // oyunPaneli
        // 
        oyunPaneli.Location = new Point(12, 12);
        oyunPaneli.Name = "oyunPaneli";
        oyunPaneli.Size = new Size(420, 640);
        oyunPaneli.TabIndex = 0;
        oyunPaneli.MouseDown += OyunPaneli_MouseDown;
        oyunPaneli.PreviewKeyDown += OyunPaneli_PreviewKeyDown;
        // 
        // pnlBilgi
        // 
        pnlBilgi.Controls.Add(lblKontroller);
        pnlBilgi.Controls.Add(btnDuraklat);
        pnlBilgi.Controls.Add(btnYeniOyun);
        pnlBilgi.Controls.Add(grpAyarlar);
        pnlBilgi.Controls.Add(grpDurum);
        pnlBilgi.Controls.Add(grpSkor);
        pnlBilgi.Controls.Add(lblAltBaslik);
        pnlBilgi.Controls.Add(lblBaslik);
        pnlBilgi.Location = new Point(444, 12);
        pnlBilgi.Name = "pnlBilgi";
        pnlBilgi.Size = new Size(230, 640);
        pnlBilgi.TabIndex = 1;
        // 
        // lblKontroller
        // 
        lblKontroller.BackColor = Color.FromArgb(245, 247, 250);
        lblKontroller.BorderStyle = BorderStyle.FixedSingle;
        lblKontroller.Location = new Point(0, 492);
        lblKontroller.Name = "lblKontroller";
        lblKontroller.Padding = new Padding(8);
        lblKontroller.Size = new Size(230, 148);
        lblKontroller.TabIndex = 7;
        lblKontroller.Text = "KONTROLLER\r\n\r\nBoşluk / ↑ / W / Fare : Zıpla\r\nP / Esc : Duraklat - Devam\r\nR : Yeni oyun\r\nEnter : Game Over sonrası başlat\r\nM : Ses aç / kapat";
        // 
        // btnDuraklat
        // 
        btnDuraklat.Enabled = false;
        btnDuraklat.Location = new Point(0, 442);
        btnDuraklat.Name = "btnDuraklat";
        btnDuraklat.Size = new Size(230, 36);
        btnDuraklat.TabIndex = 6;
        btnDuraklat.TabStop = false;
        btnDuraklat.Text = "Duraklat (P)";
        btnDuraklat.UseVisualStyleBackColor = true;
        btnDuraklat.Click += BtnDuraklat_Click;
        // 
        // btnYeniOyun
        // 
        btnYeniOyun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnYeniOyun.Location = new Point(0, 398);
        btnYeniOyun.Name = "btnYeniOyun";
        btnYeniOyun.Size = new Size(230, 38);
        btnYeniOyun.TabIndex = 5;
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Text = "Yeni Oyun (R)";
        btnYeniOyun.UseVisualStyleBackColor = true;
        btnYeniOyun.Click += BtnYeniOyun_Click;
        // 
        // grpAyarlar
        // 
        grpAyarlar.Controls.Add(chkSes);
        grpAyarlar.Controls.Add(cmbZorluk);
        grpAyarlar.Controls.Add(lblZorluk);
        grpAyarlar.Location = new Point(0, 302);
        grpAyarlar.Name = "grpAyarlar";
        grpAyarlar.Size = new Size(230, 84);
        grpAyarlar.TabIndex = 4;
        grpAyarlar.TabStop = false;
        grpAyarlar.Text = "Ayarlar";
        // 
        // chkSes
        // 
        chkSes.AutoSize = true;
        chkSes.Checked = true;
        chkSes.CheckState = CheckState.Checked;
        chkSes.Location = new Point(14, 54);
        chkSes.Name = "chkSes";
        chkSes.Size = new Size(94, 19);
        chkSes.TabIndex = 2;
        chkSes.TabStop = false;
        chkSes.Text = "Ses efektleri";
        chkSes.UseVisualStyleBackColor = true;
        chkSes.CheckedChanged += ChkSes_CheckedChanged;
        // 
        // cmbZorluk
        // 
        cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbZorluk.FormattingEnabled = true;
        cmbZorluk.Location = new Point(72, 22);
        cmbZorluk.Name = "cmbZorluk";
        cmbZorluk.Size = new Size(144, 23);
        cmbZorluk.TabIndex = 1;
        cmbZorluk.TabStop = false;
        cmbZorluk.SelectedIndexChanged += CmbZorluk_SelectedIndexChanged;
        // 
        // lblZorluk
        // 
        lblZorluk.AutoSize = true;
        lblZorluk.Location = new Point(12, 26);
        lblZorluk.Name = "lblZorluk";
        lblZorluk.Size = new Size(44, 15);
        lblZorluk.TabIndex = 0;
        lblZorluk.Text = "Zorluk:";
        // 
        // grpDurum
        // 
        grpDurum.Controls.Add(lblHiz);
        grpDurum.Controls.Add(lblSeviye);
        grpDurum.Controls.Add(lblDurum);
        grpDurum.Location = new Point(0, 190);
        grpDurum.Name = "grpDurum";
        grpDurum.Size = new Size(230, 102);
        grpDurum.TabIndex = 3;
        grpDurum.TabStop = false;
        grpDurum.Text = "Oyun Bilgisi";
        // 
        // lblHiz
        // 
        lblHiz.AutoSize = true;
        lblHiz.Location = new Point(12, 72);
        lblHiz.Name = "lblHiz";
        lblHiz.Size = new Size(85, 15);
        lblHiz.TabIndex = 2;
        lblHiz.Text = "Hız: 180 px/sn";
        // 
        // lblSeviye
        // 
        lblSeviye.AutoSize = true;
        lblSeviye.Location = new Point(12, 48);
        lblSeviye.Name = "lblSeviye";
        lblSeviye.Size = new Size(52, 15);
        lblSeviye.TabIndex = 1;
        lblSeviye.Text = "Seviye: 1";
        // 
        // lblDurum
        // 
        lblDurum.AutoSize = true;
        lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDurum.Location = new Point(12, 24);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(86, 15);
        lblDurum.TabIndex = 0;
        lblDurum.Text = "Durum: Hazır";
        // 
        // grpSkor
        // 
        grpSkor.Controls.Add(lblRekor);
        grpSkor.Controls.Add(lblSkor);
        grpSkor.Location = new Point(0, 70);
        grpSkor.Name = "grpSkor";
        grpSkor.Size = new Size(230, 112);
        grpSkor.TabIndex = 2;
        grpSkor.TabStop = false;
        grpSkor.Text = "Skor";
        // 
        // lblRekor
        // 
        lblRekor.AutoSize = true;
        lblRekor.ForeColor = Color.FromArgb(180, 100, 20);
        lblRekor.Location = new Point(14, 84);
        lblRekor.Name = "lblRekor";
        lblRekor.Size = new Size(77, 15);
        lblRekor.TabIndex = 1;
        lblRekor.Text = "En yüksek: 0";
        // 
        // lblSkor
        // 
        lblSkor.AutoSize = true;
        lblSkor.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblSkor.Location = new Point(8, 22);
        lblSkor.Name = "lblSkor";
        lblSkor.Size = new Size(46, 54);
        lblSkor.TabIndex = 0;
        lblSkor.Text = "0";
        // 
        // lblAltBaslik
        // 
        lblAltBaslik.AutoSize = true;
        lblAltBaslik.ForeColor = SystemColors.GrayText;
        lblAltBaslik.Location = new Point(2, 40);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Size = new Size(197, 15);
        lblAltBaslik.TabIndex = 1;
        lblAltBaslik.Text = "YMH 219 • Nesne Tabanlı Programlama";
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(230, 140, 20);
        lblBaslik.Location = new Point(0, 2);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(165, 32);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "FLAPPY BIRD";
        // 
        // tmrOyun
        // 
        tmrOyun.Interval = 15;
        tmrOyun.Tick += TmrOyun_Tick;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(686, 664);
        Controls.Add(pnlBilgi);
        Controls.Add(oyunPaneli);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Flappy Bird - YMH219";
        Deactivate += AnaForm_Deactivate;
        Load += AnaForm_Load;
        KeyDown += AnaForm_KeyDown;
        KeyUp += AnaForm_KeyUp;
        pnlBilgi.ResumeLayout(false);
        pnlBilgi.PerformLayout();
        grpAyarlar.ResumeLayout(false);
        grpAyarlar.PerformLayout();
        grpDurum.ResumeLayout(false);
        grpDurum.PerformLayout();
        grpSkor.ResumeLayout(false);
        grpSkor.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.OyunPaneli oyunPaneli;
    private Panel pnlBilgi;
    private Label lblBaslik;
    private Label lblAltBaslik;
    private GroupBox grpSkor;
    private Label lblSkor;
    private Label lblRekor;
    private GroupBox grpDurum;
    private Label lblDurum;
    private Label lblSeviye;
    private Label lblHiz;
    private GroupBox grpAyarlar;
    private Label lblZorluk;
    private ComboBox cmbZorluk;
    private CheckBox chkSes;
    private Button btnYeniOyun;
    private Button btnDuraklat;
    private Label lblKontroller;
    private System.Windows.Forms.Timer tmrOyun;
    private ToolTip toolTip;
}
