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

        // Ücret ve kasa bilgileri
        decimal saatlikUcret = 40;    // otomobil için saatlik ücret (yönetici değiştirebilir)
        decimal gunlukKasa = 0;
        int tamamlananIslem = 0;

        // Sensör simülasyonu için rastgele sayı üretici
        Random rastgele = new Random();

        // Park yeri renkleri (boş: pastel yeşil, dolu: pastel mercan)
        Color bosRenk = Color.FromArgb(186, 230, 201);
        Color doluRenk = Color.FromArgb(255, 179, 171);

        public FrmAnaSayfa(string kullaniciAdi, string rol)
        {
            InitializeComponent();
            TemaUygula();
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
            seciliYer.BackColor = doluRenk;

            doluYerSayisi++;
            DolulukGuncelle();

            lstIslemler.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm") + "] GİRİŞ   " +
                yerKodu + "   " + plaka + "   " + arac.AracTipi);

            MessageBox.Show(plaka + " plakalı araç " + yerKodu + " numaralı park yerine alındı.",
                "Araç Girişi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SecimiSifirla();
        }

        // ---------------- ÇIKIŞ VE ÖDEME ----------------

        private void btnAracCikis_Click(object sender, EventArgs e)
        {
            if (seciliYer == null || seciliYer.Tag == null)
            {
                MessageBox.Show("Lütfen dolu bir park yeri seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AracBilgisi arac = (AracBilgisi)seciliYer.Tag;
            string yerKodu = seciliYer.Text.Substring(0, 3);
            DateTime cikisZamani = DateTime.Now;

            // 1) Süre: Başlayan her saat tam saat sayılır (en az 1 saat)
            TimeSpan sure = cikisZamani - arac.GirisZamani;
            int saat = (int)Math.Ceiling(sure.TotalHours);
            if (saat < 1)
            {
                saat = 1;
            }

            // 2) Araç tipine göre saatlik ücret
            decimal aracSaatlikUcret;
            switch (arac.AracTipi)
            {
                case "SUV":
                    aracSaatlikUcret = saatlikUcret * 1.25m;
                    break;
                case "Minibüs":
                    aracSaatlikUcret = saatlikUcret * 1.75m;
                    break;
                case "Motosiklet":
                    aracSaatlikUcret = saatlikUcret * 0.5m;
                    break;
                default:
                    aracSaatlikUcret = saatlikUcret;
                    break;
            }

            decimal parkUcreti = aracSaatlikUcret * saat;

            // 3) Yoğunluk çarpanı: Doluluk %75 ve üzerindeyse ücret 1.25 katı
            decimal yogunlukCarpani = 1.00m;
            if (doluYerSayisi * 100 / toplamYerSayisi >= 75)
            {
                yogunlukCarpani = 1.25m;
            }
            parkUcreti = parkUcreti * yogunlukCarpani;

            // 4) Abonelik indirimi (sadece park ücretine uygulanır)
            decimal indirim = 0;
            if (arac.Abonelik == "Aylık")
            {
                indirim = parkUcreti * 0.20m;
            }
            else if (arac.Abonelik == "Yıllık")
            {
                indirim = parkUcreti * 0.35m;
            }

            // 5) Ek hizmetler
            decimal hizmetUcreti = 0;
            if (arac.Yikama)
            {
                hizmetUcreti = hizmetUcreti + 150;
            }
            if (arac.Sarj)
            {
                hizmetUcreti = hizmetUcreti + 120;
            }
            if (arac.Vale)
            {
                hizmetUcreti = hizmetUcreti + 100;
            }

            decimal toplamTutar = parkUcreti - indirim + hizmetUcreti;

            // 6) Ödeme fişi
            string fis = "Plaka: " + arac.Plaka + "  (" + arac.AracTipi + ")\n" +
                         "Park yeri: " + yerKodu + "\n" +
                         "Giriş: " + arac.GirisZamani.ToString("HH:mm") +
                         "   Çıkış: " + cikisZamani.ToString("HH:mm") + "\n" +
                         "Süre: " + saat + " saat\n\n" +
                         "Park ücreti: " + parkUcreti.ToString("N2") + " TL\n";

            if (yogunlukCarpani > 1)
            {
                fis = fis + "   (Yoğun saat tarifesi x1.25 uygulandı)\n";
            }

            // İndirim varsa fişte gösterilir
            if (indirim > 0)
            {
                fis = fis + "Abonelik indirimi (" + arac.Abonelik + "): -" + indirim.ToString("N2") + " TL\n";
            }

            fis = fis + "Ek hizmetler: " + hizmetUcreti.ToString("N2") + " TL\n" +
                        "---------------------------------\n" +
                        "TOPLAM: " + toplamTutar.ToString("N2") + " TL\n\n" +
                        "Ödeme alındı mı?";

            DialogResult cevap = MessageBox.Show(fis, "Çıkış ve Ödeme",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.No)
            {
                // Ödeme alınmadıysa çıkış iptal, araç park yerinde kalır
                return;
            }

            // Ödeme alındı: Kasa ve park yeri güncellenir
            KasayaEkle(toplamTutar);
            ParkYeriniBosalt(seciliYer);

            lstIslemler.Items.Insert(0, "[" + cikisZamani.ToString("HH:mm") + "] ÇIKIŞ   " +
                yerKodu + "   " + arac.Plaka + "   Ödenen: " + toplamTutar.ToString("N2") + " TL");

            SecimiSifirla();
        }

        // ---------------- YÖNETİCİ PANELİ ----------------

        private void btnUcretGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                // Sayı yerine harf yazılırsa burada FormatException oluşur
                decimal yeniUcret = decimal.Parse(txtSaatlikUcret.Text.Trim());

                if (yeniUcret <= 0)
                {
                    MessageBox.Show("Ücret 0 veya negatif olamaz.", "Geçersiz Ücret",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (yeniUcret > 1000)
                {
                    MessageBox.Show("Saatlik ücret 1000 TL'den fazla olamaz.\nOndalık sayılarda virgül kullanınız (örnek: 45,50).",
                        "Geçersiz Ücret", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                saatlikUcret = yeniUcret;

                lstIslemler.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm") + "] TARİFE  Saatlik ücret " +
                    saatlikUcret.ToString("N2") + " TL olarak güncellendi");

                MessageBox.Show("Yeni saatlik ücretler:\n\n" +
                    "Otomobil: " + saatlikUcret.ToString("N2") + " TL\n" +
                    "SUV: " + (saatlikUcret * 1.25m).ToString("N2") + " TL\n" +
                    "Minibüs: " + (saatlikUcret * 1.75m).ToString("N2") + " TL\n" +
                    "Motosiklet: " + (saatlikUcret * 0.5m).ToString("N2") + " TL",
                    "Tarife Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz.\nÖrnek: 45 veya 45,50", "Hatalı Giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSaatlikUcret.Text = saatlikUcret.ToString();
                txtSaatlikUcret.Focus();
            }
        }

        // ---------------- SENSÖR SİMÜLASYONU (IoT) ----------------

        private void chkSensorSimulasyonu_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSensorSimulasyonu.Checked)
            {
                tmrSensor.Start();
                lstIslemler.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm") + "] SENSÖR  Simülasyon başlatıldı");
            }
            else
            {
                tmrSensor.Stop();
                lstIslemler.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm") + "] SENSÖR  Simülasyon durduruldu");
            }
        }

        private void tmrSensor_Tick(object sender, EventArgs e)
        {
            // Rastgele bir park yerinin sensörü okunur (0-7 arası sayı)
            int sira = rastgele.Next(0, 8);
            Button yer;

            switch (sira)
            {
                case 0: yer = btnA1; break;
                case 1: yer = btnA2; break;
                case 2: yer = btnA3; break;
                case 3: yer = btnA4; break;
                case 4: yer = btnB1; break;
                case 5: yer = btnB2; break;
                case 6: yer = btnB3; break;
                default: yer = btnB4; break;
            }

            // Görevli şu an bu yerle işlem yapıyorsa sensör karışmaz
            if (yer == seciliYer)
            {
                return;
            }

            string yerKodu = yer.Text.Substring(0, 3);
            string saat = DateTime.Now.ToString("HH:mm");

            if (yer.Tag == null)
            {
                // Yer boş: Sensör araç algıladı, plaka tanıma ile otomatik kayıt
                AracBilgisi arac = new AracBilgisi();
                arac.Plaka = "34 SNS " + rastgele.Next(100, 1000);
                arac.AracTipi = "Otomobil";
                arac.Abonelik = "Yok";
                arac.GirisZamani = DateTime.Now;
                arac.SensorAraci = true;

                yer.Tag = arac;
                yer.Text = yerKodu + "\n" + arac.Plaka;
                yer.BackColor = doluRenk;

                doluYerSayisi++;
                DolulukGuncelle();

                lstIslemler.Items.Insert(0, "[" + saat + "] SENSÖR  " + yerKodu +
                    "   Araç algılandı: " + arac.Plaka);
            }
            else
            {
                AracBilgisi arac = (AracBilgisi)yer.Tag;

                // Görevlinin kaydettiği araçlara sensör dokunmaz
                if (arac.SensorAraci == false)
                {
                    return;
                }

                // Sensörün getirdiği araç çıkıyor: Otomatik ödeme
                decimal yogunlukCarpani = 1.00m;
                if (doluYerSayisi * 100 / toplamYerSayisi >= 75)
                {
                    yogunlukCarpani = 1.25m;
                }
                decimal ucret = saatlikUcret * yogunlukCarpani;   // en az 1 saat

                KasayaEkle(ucret);
                ParkYeriniBosalt(yer);

                lstIslemler.Items.Insert(0, "[" + saat + "] SENSÖR  " + yerKodu + "   Yer boşaldı: " +
                    arac.Plaka + "   Otomatik ödeme: " + ucret.ToString("N2") + " TL");
            }
        }

        // ---------------- YARDIMCI METOTLAR ----------------

        private void KasayaEkle(decimal tutar)
        {
            gunlukKasa = gunlukKasa + tutar;
            tamamlananIslem++;
            lblKasa.Text = "Günlük Kasa: " + gunlukKasa.ToString("N2") + " TL";
            lblIslemSayisi.Text = "Tamamlanan işlem: " + tamamlananIslem;
        }

        private void ParkYeriniBosalt(Button yer)
        {
            string yerKodu = yer.Text.Substring(0, 3);
            yer.Tag = null;
            yer.Text = yerKodu;
            yer.BackColor = bosRenk;
            doluYerSayisi--;
            DolulukGuncelle();
        }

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
                lblTarife.ForeColor = Color.FromArgb(192, 57, 43);
            }
            else
            {
                lblTarife.Text = "Tarife: Normal";
                lblTarife.ForeColor = Color.FromArgb(46, 125, 80);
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

        // ---------------- RENK TEMASI (PASTEL) ----------------

        private void TemaUygula()
        {
            Color koyuYazi = Color.FromArgb(44, 62, 80);

            // Form arka planı: pastel krem-sarı
            this.BackColor = Color.FromArgb(255, 248, 225);

            // Kutular
            KutuStili(grpParkYerleri);
            KutuStili(grpAracIslemleri);
            KutuStili(grpIslemGecmisi);
            KutuStili(grpYoneticiPaneli);
            KutuStili(grpAbonelik);
            KutuStili(grpEkHizmetler);

            // Park yerleri
            ParkYeriStili(btnA1);
            ParkYeriStili(btnA2);
            ParkYeriStili(btnA3);
            ParkYeriStili(btnA4);
            ParkYeriStili(btnB1);
            ParkYeriStili(btnB2);
            ParkYeriStili(btnB3);
            ParkYeriStili(btnB4);

            // İşlem butonları (pastel tonlar)
            ButonStili(btnAracGiris, Color.FromArgb(174, 214, 241));
            ButonStili(btnAracCikis, Color.FromArgb(255, 221, 130));
            ButonStili(btnUcretGuncelle, Color.FromArgb(174, 214, 241));
            ButonStili(btnOturumuKapat, Color.FromArgb(214, 224, 235));

            // Yazılar
            lblKullanici.ForeColor = koyuYazi;
            lblDoluluk.ForeColor = koyuYazi;
            lblSeciliYer.ForeColor = koyuYazi;
            lblKasa.ForeColor = Color.FromArgb(46, 125, 80);

            // İşlem geçmişi: Her harfi aynı genişlikte olan yazı tipi, satırlar düzgün hizalanır
            lstIslemler.Font = new Font("Consolas", 9.75f);
            lstIslemler.ForeColor = koyuYazi;
        }

        private void KutuStili(GroupBox kutu)
        {
            kutu.BackColor = Color.White;
            kutu.ForeColor = Color.FromArgb(52, 84, 122);
        }

        private void ParkYeriStili(Button yer)
        {
            yer.BackColor = bosRenk;
            yer.ForeColor = Color.FromArgb(44, 62, 80);
            yer.FlatStyle = FlatStyle.Flat;
            yer.FlatAppearance.BorderSize = 0;
            yer.Cursor = Cursors.Hand;
        }

        private void ButonStili(Button buton, Color renk)
        {
            buton.BackColor = renk;
            buton.ForeColor = Color.FromArgb(44, 62, 80);
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            buton.Cursor = Cursors.Hand;
        }
    }
}