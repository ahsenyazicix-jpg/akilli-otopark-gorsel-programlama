namespace AkilliOtopark
{
    public partial class FrmGiris : Form
    {
        int kalanHak = 3;
        public FrmGiris()
        {
            InitializeComponent();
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
                MessageBox.Show("Hoş geldiniz, Yönetici!", "Giriş Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (kullaniciAdi == "gorevli" && sifre == "1234" && rdbGorevli.Checked)
            {
                MessageBox.Show("Hoş geldiniz, Görevli!", "Giriş Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
