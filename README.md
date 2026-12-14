# 🚗 Akıllı Otopark Sistemi

C# Windows Forms ile geliştirilmiş, park yerlerinin doluluğunu anlık takip eden, ücreti otomatik hesaplayan ve sensör simülasyonu ile akıllı otopark senaryosunu gösteren masaüstü uygulaması.

**Ders:** Görsel Programlama  
**Öğretim Görevlisi:** Öğr. Gör. Hasan BALCI

## ✨ Özellikler
- 🅿️ **Canlı park haritası:** Boş yerler yeşil, dolu yerler kırmızı; dolu yerlerde plaka görünür
- 📡 **Sensör simülasyonu (IoT):** Araçların otomatik algılanması ve otomatik ödeme
- 💰 **Otomatik ücret hesaplama:** Süre, araç tipi, abonelik indirimi ve ek hizmetlere göre
- 📈 **Dinamik fiyatlandırma:** Doluluk %75'i geçince yoğun saat tarifesi (x1.25)
- 🔐 **Rol bazlı erişim:** Yönetici paneli yalnızca yöneticiye görünür
- 🛡️ **Hata yönetimi:** try-catch ve giriş kontrolleriyle hatalı veriye karşı koruma
- 📝 **İşlem geçmişi:** Tüm giriş, çıkış, tarife ve sensör olayları saatiyle listelenir

## 🖼️ Ekran Görüntüleri
### Giriş Ekranı
![Giriş Ekranı](ekran_goruntuleri/giris.png)

### Ana Ekran
![Ana Ekran](ekran_goruntuleri/ana_ekran.png)

### Çıkış ve Ödeme
![Ödeme](ekran_goruntuleri/odeme.png)

## 💵 Ücret Kuralları
| Kural | Değer |
|---|---|
| Süre | Başlayan her saat tam saat (en az 1 saat) |
| Otomobil | Yöneticinin belirlediği ücret (varsayılan 40 TL/saat) |
| SUV / Minibüs / Motosiklet | Otomobil ücreti × 1.25 / × 1.75 / × 0.50 |
| Yoğun tarife (doluluk ≥ %75) | Park ücreti × 1.25 |
| Aylık / Yıllık abonelik | %20 / %35 indirim |
| Ek hizmetler | Yıkama 150 TL, Şarj 120 TL, Vale 100 TL |

## 🛠️ Kullanılan Teknolojiler
- C# / Windows Forms (.NET 10.0)
- Visual Studio 2026
- Git ve GitHub

## ▶️ Çalıştırma
1. Depoyu klonlayın veya ZIP olarak indirin.
2. `AkilliOtopark/AkilliOtopark.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| admin | 1234 | Yönetici |
| gorevli | 1234 | Görevli |

## 🔮 Gelecek Geliştirmeler
- MySQL veritabanı entegrasyonu (veritabanı tasarımı: [akilli-otopark-veritabani](https://github.com/ahsenyazicix-jpg/akilli-otopark-veritabani))
- Gerçek park sensörleri ve plaka tanıma kameraları
- Sürücüler için mobil uygulama ve online ödeme

## 👤 Geliştirici
[Ahsen Yazıcı] – Bilgisayar Programcılığı

## 👥 Proje Grubu
- [Doğukan Aktaş]
- [Eray Yücel]
- [Serkan Tüfekçi]
