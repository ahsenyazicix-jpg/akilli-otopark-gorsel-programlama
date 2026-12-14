namespace AkilliOtopark
{
    partial class FrmAnaSayfa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpParkYerleri = new GroupBox();
            btnB4 = new Button();
            btnB3 = new Button();
            btnB2 = new Button();
            btnB1 = new Button();
            btnA4 = new Button();
            btnA3 = new Button();
            btnA2 = new Button();
            btnA1 = new Button();
            grpAracIslemleri = new GroupBox();
            btnAracCikis = new Button();
            btnAracGiris = new Button();
            grpEkHizmetler = new GroupBox();
            chkVale = new CheckBox();
            chkSarj = new CheckBox();
            chkYikama = new CheckBox();
            grpAbonelik = new GroupBox();
            rdbYillik = new RadioButton();
            rdbAylik = new RadioButton();
            rdbAbonelikYok = new RadioButton();
            cmbAracTipi = new ComboBox();
            lblAracTipi = new Label();
            txtPlaka = new TextBox();
            lblPlaka = new Label();
            lblSeciliYer = new Label();
            lblKullanici = new Label();
            lblDoluluk = new Label();
            lblTarife = new Label();
            btnOturumuKapat = new Button();
            grpIslemGecmisi = new GroupBox();
            lstIslemler = new ListBox();
            grpYoneticiPaneli = new GroupBox();
            chkSensorSimulasyonu = new CheckBox();
            lblIslemSayisi = new Label();
            lblKasa = new Label();
            btnUcretGuncelle = new Button();
            lblTL = new Label();
            txtSaatlikUcret = new TextBox();
            lblSaatlikUcret = new Label();
            tmrSensor = new System.Windows.Forms.Timer(components);
            grpParkYerleri.SuspendLayout();
            grpAracIslemleri.SuspendLayout();
            grpEkHizmetler.SuspendLayout();
            grpAbonelik.SuspendLayout();
            grpIslemGecmisi.SuspendLayout();
            grpYoneticiPaneli.SuspendLayout();
            SuspendLayout();
            // 
            // grpParkYerleri
            // 
            grpParkYerleri.BackColor = SystemColors.AppWorkspace;
            grpParkYerleri.Controls.Add(btnB4);
            grpParkYerleri.Controls.Add(btnB3);
            grpParkYerleri.Controls.Add(btnB2);
            grpParkYerleri.Controls.Add(btnB1);
            grpParkYerleri.Controls.Add(btnA4);
            grpParkYerleri.Controls.Add(btnA3);
            grpParkYerleri.Controls.Add(btnA2);
            grpParkYerleri.Controls.Add(btnA1);
            grpParkYerleri.Location = new Point(12, 44);
            grpParkYerleri.Name = "grpParkYerleri";
            grpParkYerleri.Size = new Size(500, 210);
            grpParkYerleri.TabIndex = 0;
            grpParkYerleri.TabStop = false;
            grpParkYerleri.Text = "Park Yerleri";
            // 
            // btnB4
            // 
            btnB4.BackColor = Color.LightGreen;
            btnB4.FlatStyle = FlatStyle.Flat;
            btnB4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnB4.Location = new Point(380, 120);
            btnB4.Name = "btnB4";
            btnB4.Size = new Size(100, 70);
            btnB4.TabIndex = 7;
            btnB4.Text = "B-4";
            btnB4.UseVisualStyleBackColor = false;
            btnB4.Click += ParkYeri_Click;
            // 
            // btnB3
            // 
            btnB3.BackColor = Color.LightGreen;
            btnB3.FlatStyle = FlatStyle.Flat;
            btnB3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnB3.Location = new Point(260, 120);
            btnB3.Name = "btnB3";
            btnB3.Size = new Size(100, 70);
            btnB3.TabIndex = 6;
            btnB3.Text = "B-3";
            btnB3.UseVisualStyleBackColor = false;
            btnB3.Click += ParkYeri_Click;
            // 
            // btnB2
            // 
            btnB2.BackColor = Color.LightGreen;
            btnB2.FlatStyle = FlatStyle.Flat;
            btnB2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnB2.Location = new Point(140, 120);
            btnB2.Name = "btnB2";
            btnB2.Size = new Size(100, 70);
            btnB2.TabIndex = 5;
            btnB2.Text = "B-2";
            btnB2.UseVisualStyleBackColor = false;
            btnB2.Click += ParkYeri_Click;
            // 
            // btnB1
            // 
            btnB1.BackColor = Color.LightGreen;
            btnB1.FlatStyle = FlatStyle.Flat;
            btnB1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnB1.Location = new Point(20, 120);
            btnB1.Name = "btnB1";
            btnB1.Size = new Size(100, 70);
            btnB1.TabIndex = 4;
            btnB1.Text = "B-1";
            btnB1.UseVisualStyleBackColor = false;
            btnB1.Click += ParkYeri_Click;
            // 
            // btnA4
            // 
            btnA4.BackColor = Color.LightGreen;
            btnA4.FlatStyle = FlatStyle.Flat;
            btnA4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnA4.Location = new Point(380, 30);
            btnA4.Name = "btnA4";
            btnA4.Size = new Size(100, 70);
            btnA4.TabIndex = 3;
            btnA4.Text = "A-4";
            btnA4.UseVisualStyleBackColor = false;
            btnA4.Click += ParkYeri_Click;
            // 
            // btnA3
            // 
            btnA3.BackColor = Color.LightGreen;
            btnA3.FlatStyle = FlatStyle.Flat;
            btnA3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnA3.Location = new Point(260, 30);
            btnA3.Name = "btnA3";
            btnA3.Size = new Size(100, 70);
            btnA3.TabIndex = 2;
            btnA3.Text = "A-3";
            btnA3.UseVisualStyleBackColor = false;
            btnA3.Click += ParkYeri_Click;
            // 
            // btnA2
            // 
            btnA2.BackColor = Color.LightGreen;
            btnA2.FlatStyle = FlatStyle.Flat;
            btnA2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnA2.Location = new Point(140, 30);
            btnA2.Name = "btnA2";
            btnA2.Size = new Size(100, 70);
            btnA2.TabIndex = 1;
            btnA2.Text = "A-2";
            btnA2.UseVisualStyleBackColor = false;
            btnA2.Click += ParkYeri_Click;
            // 
            // btnA1
            // 
            btnA1.BackColor = Color.LightGreen;
            btnA1.FlatStyle = FlatStyle.Flat;
            btnA1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnA1.Location = new Point(20, 30);
            btnA1.Name = "btnA1";
            btnA1.Size = new Size(100, 70);
            btnA1.TabIndex = 0;
            btnA1.Text = "A-1";
            btnA1.UseVisualStyleBackColor = false;
            btnA1.Click += ParkYeri_Click;
            // 
            // grpAracIslemleri
            // 
            grpAracIslemleri.BackColor = SystemColors.ActiveBorder;
            grpAracIslemleri.Controls.Add(btnAracCikis);
            grpAracIslemleri.Controls.Add(btnAracGiris);
            grpAracIslemleri.Controls.Add(grpEkHizmetler);
            grpAracIslemleri.Controls.Add(grpAbonelik);
            grpAracIslemleri.Controls.Add(cmbAracTipi);
            grpAracIslemleri.Controls.Add(lblAracTipi);
            grpAracIslemleri.Controls.Add(txtPlaka);
            grpAracIslemleri.Controls.Add(lblPlaka);
            grpAracIslemleri.Controls.Add(lblSeciliYer);
            grpAracIslemleri.ImeMode = ImeMode.Off;
            grpAracIslemleri.Location = new Point(532, 44);
            grpAracIslemleri.Name = "grpAracIslemleri";
            grpAracIslemleri.Size = new Size(640, 260);
            grpAracIslemleri.TabIndex = 1;
            grpAracIslemleri.TabStop = false;
            grpAracIslemleri.Text = "Araç İşlemleri";
            // 
            // btnAracCikis
            // 
            btnAracCikis.Enabled = false;
            btnAracCikis.Location = new Point(480, 165);
            btnAracCikis.Name = "btnAracCikis";
            btnAracCikis.Size = new Size(140, 45);
            btnAracCikis.TabIndex = 8;
            btnAracCikis.Text = "Çıkış ve Ödeme";
            btnAracCikis.UseVisualStyleBackColor = true;
            btnAracCikis.Click += btnAracCikis_Click;
            // 
            // btnAracGiris
            // 
            btnAracGiris.Enabled = false;
            btnAracGiris.Location = new Point(330, 165);
            btnAracGiris.Name = "btnAracGiris";
            btnAracGiris.Size = new Size(140, 45);
            btnAracGiris.TabIndex = 7;
            btnAracGiris.Text = "Araç Girişi";
            btnAracGiris.UseVisualStyleBackColor = true;
            btnAracGiris.Click += btnAracGiris_Click;
            // 
            // grpEkHizmetler
            // 
            grpEkHizmetler.Controls.Add(chkVale);
            grpEkHizmetler.Controls.Add(chkSarj);
            grpEkHizmetler.Controls.Add(chkYikama);
            grpEkHizmetler.Location = new Point(330, 30);
            grpEkHizmetler.Name = "grpEkHizmetler";
            grpEkHizmetler.Size = new Size(290, 120);
            grpEkHizmetler.TabIndex = 6;
            grpEkHizmetler.TabStop = false;
            grpEkHizmetler.Text = "Ek Hizmetler";
            // 
            // chkVale
            // 
            chkVale.AutoSize = true;
            chkVale.Location = new Point(15, 85);
            chkVale.Name = "chkVale";
            chkVale.Size = new Size(92, 19);
            chkVale.TabIndex = 2;
            chkVale.Text = "Vale (100 TL)";
            chkVale.UseVisualStyleBackColor = true;
            // 
            // chkSarj
            // 
            chkSarj.AutoSize = true;
            chkSarj.Location = new Point(15, 55);
            chkSarj.Name = "chkSarj";
            chkSarj.Size = new Size(137, 19);
            chkSarj.TabIndex = 1;
            chkSarj.Text = "Elektrikli Şarj (120 TL)";
            chkSarj.UseVisualStyleBackColor = true;
            // 
            // chkYikama
            // 
            chkYikama.AutoSize = true;
            chkYikama.Location = new Point(15, 25);
            chkYikama.Name = "chkYikama";
            chkYikama.Size = new Size(143, 19);
            chkYikama.TabIndex = 0;
            chkYikama.Text = "İç-Dış Yıkama (150 TL)";
            chkYikama.UseVisualStyleBackColor = true;
            // 
            // grpAbonelik
            // 
            grpAbonelik.Controls.Add(rdbYillik);
            grpAbonelik.Controls.Add(rdbAylik);
            grpAbonelik.Controls.Add(rdbAbonelikYok);
            grpAbonelik.Location = new Point(20, 155);
            grpAbonelik.Name = "grpAbonelik";
            grpAbonelik.Size = new Size(290, 60);
            grpAbonelik.TabIndex = 5;
            grpAbonelik.TabStop = false;
            grpAbonelik.Text = "Abonelik";
            // 
            // rdbYillik
            // 
            rdbYillik.AutoSize = true;
            rdbYillik.Location = new Point(180, 25);
            rdbYillik.Name = "rdbYillik";
            rdbYillik.Size = new Size(83, 19);
            rdbYillik.TabIndex = 2;
            rdbYillik.TabStop = true;
            rdbYillik.Text = "Yıllık (%35)";
            rdbYillik.UseVisualStyleBackColor = true;
            // 
            // rdbAylik
            // 
            rdbAylik.AutoSize = true;
            rdbAylik.Location = new Point(70, 25);
            rdbAylik.Name = "rdbAylik";
            rdbAylik.Size = new Size(84, 19);
            rdbAylik.TabIndex = 1;
            rdbAylik.Text = "Aylık (%20)";
            rdbAylik.UseVisualStyleBackColor = true;
            // 
            // rdbAbonelikYok
            // 
            rdbAbonelikYok.AutoSize = true;
            rdbAbonelikYok.Checked = true;
            rdbAbonelikYok.Location = new Point(10, 25);
            rdbAbonelikYok.Name = "rdbAbonelikYok";
            rdbAbonelikYok.Size = new Size(44, 19);
            rdbAbonelikYok.TabIndex = 0;
            rdbAbonelikYok.TabStop = true;
            rdbAbonelikYok.Text = "Yok";
            rdbAbonelikYok.UseVisualStyleBackColor = true;
            // 
            // cmbAracTipi
            // 
            cmbAracTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAracTipi.FormattingEnabled = true;
            cmbAracTipi.Items.AddRange(new object[] { "Otomobil", "", "SUV", "Minibüs", "Motosiklet", "", "" });
            cmbAracTipi.Location = new Point(120, 112);
            cmbAracTipi.Name = "cmbAracTipi";
            cmbAracTipi.Size = new Size(180, 23);
            cmbAracTipi.TabIndex = 4;
            // 
            // lblAracTipi
            // 
            lblAracTipi.AutoSize = true;
            lblAracTipi.Location = new Point(20, 115);
            lblAracTipi.Name = "lblAracTipi";
            lblAracTipi.Size = new Size(57, 15);
            lblAracTipi.TabIndex = 3;
            lblAracTipi.Text = "Araç Tipi:";
            // 
            // txtPlaka
            // 
            txtPlaka.CharacterCasing = CharacterCasing.Upper;
            txtPlaka.Location = new Point(120, 72);
            txtPlaka.MaxLength = 12;
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(180, 23);
            txtPlaka.TabIndex = 2;
            // 
            // lblPlaka
            // 
            lblPlaka.AutoSize = true;
            lblPlaka.Location = new Point(20, 75);
            lblPlaka.Name = "lblPlaka";
            lblPlaka.Size = new Size(38, 15);
            lblPlaka.TabIndex = 1;
            lblPlaka.Text = "Plaka:";
            // 
            // lblSeciliYer
            // 
            lblSeciliYer.AutoSize = true;
            lblSeciliYer.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSeciliYer.Location = new Point(20, 30);
            lblSeciliYer.Name = "lblSeciliYer";
            lblSeciliYer.Size = new Size(111, 17);
            lblSeciliYer.TabIndex = 0;
            lblSeciliYer.Text = "Seçili park yeri: -";
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblKullanici.Location = new Point(12, 12);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(90, 17);
            lblKullanici.TabIndex = 2;
            lblKullanici.Text = "Giriş yapan: -";
            // 
            // lblDoluluk
            // 
            lblDoluluk.AutoSize = true;
            lblDoluluk.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDoluluk.Location = new Point(530, 12);
            lblDoluluk.Name = "lblDoluluk";
            lblDoluluk.Size = new Size(118, 17);
            lblDoluluk.TabIndex = 3;
            lblDoluluk.Text = "Doluluk: 0/8 (%0)";
            // 
            // lblTarife
            // 
            lblTarife.AutoSize = true;
            lblTarife.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTarife.Location = new Point(214, 14);
            lblTarife.Name = "lblTarife";
            lblTarife.Size = new Size(97, 17);
            lblTarife.TabIndex = 4;
            lblTarife.Text = "Tarife: Normal";
            // 
            // btnOturumuKapat
            // 
            btnOturumuKapat.Location = new Point(1040, 8);
            btnOturumuKapat.Name = "btnOturumuKapat";
            btnOturumuKapat.Size = new Size(130, 30);
            btnOturumuKapat.TabIndex = 5;
            btnOturumuKapat.Text = "Oturumu Kapat";
            btnOturumuKapat.UseVisualStyleBackColor = true;
            btnOturumuKapat.Click += btnOturumuKapat_Click;
            // 
            // grpIslemGecmisi
            // 
            grpIslemGecmisi.BackColor = SystemColors.ActiveCaption;
            grpIslemGecmisi.Controls.Add(lstIslemler);
            grpIslemGecmisi.Location = new Point(12, 265);
            grpIslemGecmisi.Name = "grpIslemGecmisi";
            grpIslemGecmisi.Size = new Size(500, 430);
            grpIslemGecmisi.TabIndex = 6;
            grpIslemGecmisi.TabStop = false;
            grpIslemGecmisi.Text = "İşlem Geçmişi";
            // 
            // lstIslemler
            // 
            lstIslemler.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstIslemler.FormattingEnabled = true;
            lstIslemler.Location = new Point(10, 25);
            lstIslemler.Name = "lstIslemler";
            lstIslemler.Size = new Size(480, 394);
            lstIslemler.TabIndex = 0;
            // 
            // grpYoneticiPaneli
            // 
            grpYoneticiPaneli.BackColor = SystemColors.ControlDark;
            grpYoneticiPaneli.Controls.Add(chkSensorSimulasyonu);
            grpYoneticiPaneli.Controls.Add(lblIslemSayisi);
            grpYoneticiPaneli.Controls.Add(lblKasa);
            grpYoneticiPaneli.Controls.Add(btnUcretGuncelle);
            grpYoneticiPaneli.Controls.Add(lblTL);
            grpYoneticiPaneli.Controls.Add(txtSaatlikUcret);
            grpYoneticiPaneli.Controls.Add(lblSaatlikUcret);
            grpYoneticiPaneli.Location = new Point(530, 315);
            grpYoneticiPaneli.Name = "grpYoneticiPaneli";
            grpYoneticiPaneli.Size = new Size(640, 380);
            grpYoneticiPaneli.TabIndex = 7;
            grpYoneticiPaneli.TabStop = false;
            grpYoneticiPaneli.Text = "Yönetici Paneli";
            // 
            // chkSensorSimulasyonu
            // 
            chkSensorSimulasyonu.AutoSize = true;
            chkSensorSimulasyonu.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            chkSensorSimulasyonu.Location = new Point(20, 200);
            chkSensorSimulasyonu.Name = "chkSensorSimulasyonu";
            chkSensorSimulasyonu.Size = new Size(225, 21);
            chkSensorSimulasyonu.TabIndex = 6;
            chkSensorSimulasyonu.Text = "Sensör simülasyonunu başlat (IoT)";
            chkSensorSimulasyonu.UseVisualStyleBackColor = true;
            chkSensorSimulasyonu.CheckedChanged += chkSensorSimulasyonu_CheckedChanged;
            // 
            // lblIslemSayisi
            // 
            lblIslemSayisi.AutoSize = true;
            lblIslemSayisi.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblIslemSayisi.Location = new Point(20, 140);
            lblIslemSayisi.Name = "lblIslemSayisi";
            lblIslemSayisi.Size = new Size(129, 17);
            lblIslemSayisi.TabIndex = 5;
            lblIslemSayisi.Text = "Tamamlanan işlem: 0";
            // 
            // lblKasa
            // 
            lblKasa.AutoSize = true;
            lblKasa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKasa.Location = new Point(20, 100);
            lblKasa.Name = "lblKasa";
            lblKasa.Size = new Size(197, 25);
            lblKasa.TabIndex = 4;
            lblKasa.Text = "Günlük Kasa: 0,00 TL";
            // 
            // btnUcretGuncelle
            // 
            btnUcretGuncelle.Location = new Point(370, 33);
            btnUcretGuncelle.Name = "btnUcretGuncelle";
            btnUcretGuncelle.Size = new Size(150, 35);
            btnUcretGuncelle.TabIndex = 3;
            btnUcretGuncelle.Text = "Ücreti Güncelle";
            btnUcretGuncelle.UseVisualStyleBackColor = true;
            btnUcretGuncelle.Click += btnUcretGuncelle_Click;
            // 
            // lblTL
            // 
            lblTL.AutoSize = true;
            lblTL.Location = new Point(325, 40);
            lblTL.Name = "lblTL";
            lblTL.Size = new Size(20, 15);
            lblTL.TabIndex = 2;
            lblTL.Text = "TL";
            // 
            // txtSaatlikUcret
            // 
            txtSaatlikUcret.Location = new Point(220, 37);
            txtSaatlikUcret.Name = "txtSaatlikUcret";
            txtSaatlikUcret.Size = new Size(100, 23);
            txtSaatlikUcret.TabIndex = 1;
            txtSaatlikUcret.Text = "40";
            // 
            // lblSaatlikUcret
            // 
            lblSaatlikUcret.AutoSize = true;
            lblSaatlikUcret.Location = new Point(20, 40);
            lblSaatlikUcret.Name = "lblSaatlikUcret";
            lblSaatlikUcret.Size = new Size(136, 15);
            lblSaatlikUcret.TabIndex = 0;
            lblSaatlikUcret.Text = "Saatlik ücret (Otomobil):";
            // 
            // tmrSensor
            // 
            tmrSensor.Interval = 4000;
            tmrSensor.Tick += tmrSensor_Tick;
            // 
            // FrmAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 711);
            Controls.Add(grpYoneticiPaneli);
            Controls.Add(grpIslemGecmisi);
            Controls.Add(btnOturumuKapat);
            Controls.Add(lblTarife);
            Controls.Add(lblDoluluk);
            Controls.Add(lblKullanici);
            Controls.Add(grpAracIslemleri);
            Controls.Add(grpParkYerleri);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Otopark - Kontrol Paneli";
            Load += FrmAnaSayfa_Load;
            grpParkYerleri.ResumeLayout(false);
            grpAracIslemleri.ResumeLayout(false);
            grpAracIslemleri.PerformLayout();
            grpEkHizmetler.ResumeLayout(false);
            grpEkHizmetler.PerformLayout();
            grpAbonelik.ResumeLayout(false);
            grpAbonelik.PerformLayout();
            grpIslemGecmisi.ResumeLayout(false);
            grpYoneticiPaneli.ResumeLayout(false);
            grpYoneticiPaneli.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpParkYerleri;
        private Button btnB4;
        private Button btnB3;
        private Button btnB2;
        private Button btnB1;
        private Button btnA4;
        private Button btnA3;
        private Button btnA2;
        private Button btnA1;
        private GroupBox grpAracIslemleri;
        private Label lblSeciliYer;
        private TextBox txtPlaka;
        private Label lblPlaka;
        private GroupBox grpAbonelik;
        private ComboBox cmbAracTipi;
        private Label lblAracTipi;
        private RadioButton rdbYillik;
        private RadioButton rdbAylik;
        private RadioButton rdbAbonelikYok;
        private GroupBox grpEkHizmetler;
        private CheckBox chkVale;
        private CheckBox chkSarj;
        private CheckBox chkYikama;
        private Button btnAracCikis;
        private Button btnAracGiris;
        private Label lblKullanici;
        private Label lblDoluluk;
        private Label lblTarife;
        private Button btnOturumuKapat;
        private GroupBox grpIslemGecmisi;
        private ListBox lstIslemler;
        private GroupBox grpYoneticiPaneli;
        private Label lblSaatlikUcret;
        private Label lblTL;
        private TextBox txtSaatlikUcret;
        private Button btnUcretGuncelle;
        private CheckBox chkSensorSimulasyonu;
        private Label lblIslemSayisi;
        private Label lblKasa;
        private System.Windows.Forms.Timer tmrSensor;
    }
}