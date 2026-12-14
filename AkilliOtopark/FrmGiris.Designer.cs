namespace AkilliOtopark
{
    partial class FrmGiris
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
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkSifreGoster = new CheckBox();
            grpRol = new GroupBox();
            rdbGorevli = new RadioButton();
            rdbYonetici = new RadioButton();
            btnGiris = new Button();
            btnKapat = new Button();
            grpRol.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(60, 51);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(237, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI OTOPARK SİSTEMİ";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKullaniciAdi.Location = new Point(83, 118);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(77, 15);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(165, 115);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(100, 23);
            txtKullaniciAdi.TabIndex = 2;
            txtKullaniciAdi.TextChanged += txtKullaniciAdi_TextChanged;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSifre.Location = new Point(83, 163);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(37, 15);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(165, 160);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(100, 23);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            txtSifre.TextChanged += txtSifre_TextChanged;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkSifreGoster.Location = new Point(165, 189);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(101, 19);
            chkSifreGoster.TabIndex = 5;
            chkSifreGoster.Text = "Şifreyi göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // grpRol
            // 
            grpRol.Controls.Add(rdbGorevli);
            grpRol.Controls.Add(rdbYonetici);
            grpRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpRol.Location = new Point(165, 214);
            grpRol.Name = "grpRol";
            grpRol.Size = new Size(113, 69);
            grpRol.TabIndex = 6;
            grpRol.TabStop = false;
            grpRol.Text = "Giriş Türü";
            // 
            // rdbGorevli
            // 
            rdbGorevli.AutoSize = true;
            rdbGorevli.Location = new Point(13, 42);
            rdbGorevli.Name = "rdbGorevli";
            rdbGorevli.Size = new Size(66, 19);
            rdbGorevli.TabIndex = 1;
            rdbGorevli.Text = "Görevli";
            rdbGorevli.UseVisualStyleBackColor = true;
            // 
            // rdbYonetici
            // 
            rdbYonetici.AutoSize = true;
            rdbYonetici.Location = new Point(13, 20);
            rdbYonetici.Name = "rdbYonetici";
            rdbYonetici.Size = new Size(69, 19);
            rdbYonetici.TabIndex = 0;
            rdbYonetici.Text = "Yönetici";
            rdbYonetici.UseVisualStyleBackColor = true;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.CornflowerBlue;
            btnGiris.Enabled = false;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGiris.Location = new Point(118, 297);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(75, 32);
            btnGiris.TabIndex = 7;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.CornflowerBlue;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnKapat.Location = new Point(203, 297);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(75, 32);
            btnKapat.TabIndex = 8;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(384, 341);
            Controls.Add(btnKapat);
            Controls.Add(btnGiris);
            Controls.Add(grpRol);
            Controls.Add(chkSifreGoster);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Otopark - Giriş";
            grpRol.ResumeLayout(false);
            grpRol.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private GroupBox grpRol;
        private RadioButton rdbGorevli;
        private RadioButton rdbYonetici;
        private Button btnGiris;
        private Button btnKapat;
    }
}
