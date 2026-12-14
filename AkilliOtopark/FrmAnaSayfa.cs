namespace AkilliOtopark
{
    public partial class FrmAnaSayfa : Form
    {
        // Giriş yapan kişinin bilgileri (giriş ekranından gelir)
        string aktifKullanici = "";
        string aktifRol = "";

        // Otoparkın anlık durumu
        Button? seciliYer = null;     // tıklanan park yeri butonu
        int doluYerSayisi = 0;
        int toplamYerSayisi = 8;

        public FrmAnaSayfa(string kullaniciAdi, string rol)
        {
            InitializeComponent();
            aktifKullanici = kullaniciAdi;
            aktifRol = rol;
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            lblKullanici.Text = "Giriş yapan: " + aktifKullanici + " (" + aktifRol + ")";

            // Yönetici paneli sadece yöneticiye görünür
            if (aktifRol == "Yönetici")
            {
                grpYoneticiPaneli.Visible = true;
            }
            else
            {
                grpYoneticiPaneli.Visible = false;
            }

            // Park yeri seçilene kadar giriş alanları kapalı
            GirisAlanlariniAyarla(false);
            DolulukGuncelle();
        }

        // ---------------- PARK YERİ SEÇİMİ ----------------

        private void ParkYeri_Click(object sender, EventArgs e)
        {
            // Hangi butona tıklandığını sender söyler
            seciliYer = (Button)sender;
            string yerKodu = seciliYer.Text.Substring(0, 3);
            lblSeciliYer.Text = "Seçili park yeri: " + yerKodu;

            if (seciliYer.Tag == null)
            {
                // BOŞ YER: Araç girişi yapılabilir
                FormuTemizle();
                GirisAlanlariniAyarla(true);
                btnAracGiris.Enabled = true;
                btnAracCikis.Enabled = false;
                txtPlaka.Focus();
            }
            else
            {
                // DOLU YER: Aracın bilgileri gösterilir, çıkış yapılabilir
                AracBilgisi arac = (AracBilgisi)seciliYer.Tag;

                txtPlaka.Text = arac.Plaka;
                cmbAracTipi.SelectedItem = arac.AracTipi;

                switch (arac.Abonelik)
                {
                    case "Aylık":
                        rdbAylik.Checked = true;
                        break;
                    case "Yıllık":
                        rdbYillik.Checked = true;
                        break;
                    default:
                        rdbAbonelikYok.Checked = true;
                        break;
                }

                chkYikama.Checked = arac.Yikama;
                chkSarj.Checked = arac.Sarj;
                chkVale.Checked = arac.Vale;

                GirisAlanlariniAyarla(false);
                btnAracGiris.Enabled = false;
                btnAracCikis.Enabled = true;
            }
        }

        // ---------------- ARAÇ GİRİŞİ ----------------

        private void btnAracGiris_Click(object sender, EventArgs e)
        {
            if (seciliYer == null)
            {
                MessageBox.Show("Lütfen önce bir park yeri seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string plaka = txtPlaka.Text.Trim();

            // 1) Plaka boş mu?
            if (plaka == "")
            {
                MessageBox.Show("Lütfen plaka giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlaka.Focus();
                return;
            }

            // 2) Plaka yeterince uzun mu?
            if (plaka.Length < 7)
            {
                MessageBox.Show("Plaka en az 7 karakter olmalıdır.\nÖrnek: 34 ABC 123", "Hatalı Plaka",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlaka.Focus();
                return;
            }

            // 3) Plaka il koduyla mı başlıyor? (İlk iki karakter sayı olmalı)
            int ilKodu;
            try
            {
                ilKodu = int.Parse(plaka.Substring(0, 2));
            }
            catch (FormatException)
            {
                MessageBox.Show("Plaka, il kodu (01-81) ile başlamalıdır.\nÖrnek: 34 ABC 123", "Hatalı Plaka",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPlaka.Focus();
                return;
            }

            // 4) İl kodu 01-81 arasında mı?
            if (ilKodu < 1 || ilKodu > 81)
            {
                MessageBox.Show("Geçersiz il kodu: " + ilKodu + "\nİl kodu 01 ile 81 arasında olmalıdır.", "Hatalı Plaka",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlaka.Focus();
                return;
            }

            // 5) Araç tipi seçildi mi?
            if (cmbAracTipi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç tipini seçiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tüm kontroller geçti: Araç bilgilerini oluştur
            AracBilgisi arac = new AracBilgisi();
            arac.Plaka = plaka;
            arac.AracTipi = cmbAracTipi.Text;

            if (rdbAylik.Checked)
            {
                arac.Abonelik = "Aylık";
            }
            else if (rdbYillik.Checked)
            {
                arac.Abonelik = "Yıllık";
            }
            else
            {
                arac.Abonelik = "Yok";
            }

            arac.Yikama = chkYikama.Checked;
            arac.Sarj = chkSarj.Checked;
            arac.Vale = chkVale.Checked;
            arac.GirisZamani = DateTime.Now;

            // Aracı park yerine yerleştir
            string yerKodu = seciliYer.Text.Substring(0, 3);
            seciliYer.Tag = arac;
            seciliYer.Text = yerKodu + "\n" + plaka;
            seciliYer.BackColor = Color.LightCoral;

            doluYerSayisi++;
            DolulukGuncelle();

            lstIslemler.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm") + "] GİRİŞ   " +
                yerKodu + "   " + plaka + "   " + arac.AracTipi);

            MessageBox.Show(plaka + " plakalı araç " + yerKodu + " numaralı park yerine alındı.",
                "Araç Girişi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SecimiSifirla();
        }

        // ---------------- YARDIMCI METOTLAR ----------------

        private void GirisAlanlariniAyarla(bool acik)
        {
            txtPlaka.Enabled = acik;
            cmbAracTipi.Enabled = acik;
            grpAbonelik.Enabled = acik;
            grpEkHizmetler.Enabled = acik;
        }

        private void FormuTemizle()
        {
            txtPlaka.Clear();
            cmbAracTipi.SelectedIndex = -1;
            rdbAbonelikYok.Checked = true;
            chkYikama.Checked = false;
            chkSarj.Checked = false;
            chkVale.Checked = false;
        }

        private void SecimiSifirla()
        {
            seciliYer = null;
            lblSeciliYer.Text = "Seçili park yeri: -";
            FormuTemizle();
            GirisAlanlariniAyarla(false);
            btnAracGiris.Enabled = false;
            btnAracCikis.Enabled = false;
        }

        private void DolulukGuncelle()
        {
            int yuzde = doluYerSayisi * 100 / toplamYerSayisi;
            lblDoluluk.Text = "Doluluk: " + doluYerSayisi + "/" + toplamYerSayisi + " (%" + yuzde + ")";

            if (yuzde >= 75)
            {
                lblTarife.Text = "Tarife: Yoğun (x1.25)";
                lblTarife.ForeColor = Color.Red;
            }
            else
            {
                lblTarife.Text = "Tarife: Normal";
                lblTarife.ForeColor = Color.Green;
            }
        }

        // ---------------- OTURUM ----------------

        private void btnOturumuKapat_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?",
                "Oturumu Kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnOturumuKapat_Click_1(object sender, EventArgs e)
        {

        }
    }
}