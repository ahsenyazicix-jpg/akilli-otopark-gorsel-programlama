namespace AkilliOtopark
{
    public partial class FrmGiris : Form
    {
        int kalanHak = 3;

        public FrmGiris()
        {
            InitializeComponent();
            TemaUygula();
        }

        private void txtKullaniciAdi_TextChanged(object sender, EventArgs e)
        {
            AlanlariKontrolEt();
        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {
            AlanlariKontrolEt();
        }

        private void AlanlariKontrolEt()
        {
            if (txtKullaniciAdi.Text.Trim() != "" && txtSifre.Text != "")
            {
                btnGiris.Enabled = true;
            }
            else
            {
                btnGiris.Enabled = false;
            }
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSifreGoster.Checked)
            {
                txtSifre.UseSystemPasswordChar = false;
            }
            else
            {
                txtSifre.UseSystemPasswordChar = true;
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // 1) Rol seçilmiş mi?
            if (rdbYonetici.Checked == false && rdbGorevli.Checked == false)
            {
                MessageBox.Show("Lütfen giriş türünü (Yönetici / Görevli) seçiniz.",
                    "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            // 2) Bilgiler doğru mu?
            if (kullaniciAdi == "admin" && sifre == "1234" && rdbYonetici.Checked)
            {
                PaneliAc(kullaniciAdi, "Yönetici");
            }
            else if (kullaniciAdi == "gorevli" && sifre == "1234" && rdbGorevli.Checked)
            {
                PaneliAc(kullaniciAdi, "Görevli");
            }
            else
            {
                kalanHak--;

                if (kalanHak > 0)
                {
                    MessageBox.Show("Kullanıcı adı, şifre veya giriş türü hatalı!\nKalan deneme hakkı: " + kalanHak,
                        "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
                else
                {
                    MessageBox.Show("Deneme hakkınız doldu. Güvenlik nedeniyle giriş engellendi.",
                        "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnGiris.Enabled = false;
                    txtKullaniciAdi.Enabled = false;
                    txtSifre.Enabled = false;
                    grpRol.Enabled = false;
                }
            }
        }

        private void PaneliAc(string kullaniciAdi, string rol)
        {
            FrmAnaSayfa anaSayfa = new FrmAnaSayfa(kullaniciAdi, rol);
            this.Hide();
            anaSayfa.ShowDialog();

            // Ana ekran kapanınca (oturum kapatılınca) giriş ekranı temizlenip tekrar gösterilir
            txtSifre.Clear();
            rdbYonetici.Checked = false;
            rdbGorevli.Checked = false;
            kalanHak = 3;
            this.Show();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ---------------- RENK TEMASI (PASTEL) ----------------

        private void TemaUygula()
        {
            this.BackColor = Color.FromArgb(255, 248, 225);
            lblBaslik.ForeColor = Color.FromArgb(52, 84, 122);

            btnGiris.BackColor = Color.FromArgb(174, 214, 241);
            btnGiris.ForeColor = Color.FromArgb(44, 62, 80);
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Cursor = Cursors.Hand;

            btnKapat.BackColor = Color.FromArgb(214, 224, 235);
            btnKapat.ForeColor = Color.FromArgb(44, 62, 80);
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Cursor = Cursors.Hand;
        }
    }
}