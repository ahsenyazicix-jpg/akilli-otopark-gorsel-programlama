namespace AkilliOtopark
{
    // Park yerindeki aracın bilgilerini bir arada tutan sınıf
    public class AracBilgisi
    {
        public string Plaka { get; set; } = "";
        public string AracTipi { get; set; } = "";
        public string Abonelik { get; set; } = "";
        public bool Yikama { get; set; }
        public bool Sarj { get; set; }
        public bool Vale { get; set; }
        public DateTime GirisZamani { get; set; }
        public bool SensorAraci { get; set; }   // true ise araç sensör simülasyonuyla geldi
    }
}