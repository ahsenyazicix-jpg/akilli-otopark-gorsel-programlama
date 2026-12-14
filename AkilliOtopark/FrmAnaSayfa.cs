namespace AkilliOtopark
{
    public partial class FrmAnaSayfa : Form
    {
        // Giriş yapan kişinin bilgileri (giriş ekranından gelir)
        string aktifKullanici = "";
        string aktifRol = "";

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
        }

        private void btnOturumuKapat_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?",
                "Oturumu Kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}