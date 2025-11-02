// Yeni dosya adı: FormBoyutlandirici.cs

using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MatematikOyunu
{
    // Bu sınıf, bir formun ve içindeki tüm kontrollerin (buton, label vb.)
    // form yeniden boyutlandırıldığında orantılı olarak büyüyüp küçülmesini sağlar.
    // Bir kere yazıp bütün projelerimizde kullanabiliriz.
    public class FormBoyutlandirici
    {
        // Formdaki her bir kontrolün orijinal boyut, konum ve font bilgilerini
        // saklamak için kullandığımız küçük bir iç sınıf (nested class).
        private class KontrolIlkHali
        {
            public Rectangle OrijinalKonumBoyut;
            public float OrijinalYaziBoyutu;
            public Image OrijinalResim;
            public bool ArkaPlanResmiMi;
        }

        // Sınıfın genelinde kullanacağımız değişkenler (fields).
        // '_' ile başlaması, bunların private (bu sınıfa özel) olduğunu gösteren yaygın bir kural.
        private Form _izlenenForm;
        private SizeF _orijinalFormBoyutu;
        private Dictionary<Control, KontrolIlkHali> _kontrolKayitlari;

        // Bu 'constructor' metodu. 'new FormBoyutlandirici(this)' yazdığımızda çalışır.
        // Boyutlandırılacak formu alır ve olaylarını dinlemeye başlar.
        public FormBoyutlandirici(Form form)
        {
            _izlenenForm = form;
            _kontrolKayitlari = new Dictionary<Control, KontrolIlkHali>();

            // Formun 'Load' ve 'Resize' olaylarına kendi metotlarımızı bağlıyoruz.
            // Yani, "Form yüklendiğinde benim metodumu çağır", "Form boyutlandığında benim metodumu çağır".
            _izlenenForm.Load += FormYuklendiginde;
            _izlenenForm.Resize += FormBoyutlandiginda;
        }

        // Form ilk kez yüklendiğinde tetiklenir.
        private void FormYuklendiginde(object sender, System.EventArgs e)
        {
            // O anki form boyutunu ve içindeki tüm kontrollerin bilgilerini hafızaya alıyoruz.
            _orijinalFormBoyutu = _izlenenForm.ClientSize;
            _kontrolKayitlari.Clear();
            TumKontrolleriKaydet(_izlenenForm.Controls);
        }

        // Form her yeniden boyutlandırıldığında tetiklenir.
        private void FormBoyutlandiginda(object sender, System.EventArgs e)
        {
            KontrolleriUyarla();
        }

        // Ana metot. Boyutlandırma işlemini başlatır.
        public void KontrolleriUyarla()
        {
            if (_orijinalFormBoyutu.Width == 0 || _orijinalFormBoyutu.Height == 0) return;

            // Yeni boyutun orijinal boyuta oranını hesaplıyoruz. (örn: 1.5 kat büyümüş)
            float genislikOrani = _izlenenForm.ClientSize.Width / _orijinalFormBoyutu.Width;
            float yukseklikOrani = _izlenenForm.ClientSize.Height / _orijinalFormBoyutu.Height;

            // Bu oranları kullanarak tüm kontrolleri güncelliyoruz.
            AltKontrolleriUyarla(_izlenenForm.Controls, genislikOrani, yukseklikOrani);
        }

        // Özyinelemeli (recursive) bir metot. Formdaki tüm kontrolleri ve onların da içindeki
        // kontrolleri (örn: bir panelin içindeki butonlar) tek tek gezer ve bilgilerini kaydeder.
        private void TumKontrolleriKaydet(Control.ControlCollection controls)
        {
            foreach (Control kontrol in controls)
            {
                Image kaydedilecekResim = null;
                bool arkaPlanMi = false;

                // Kontrolün türüne göre resmini alıyoruz. Bu 'is' keyword'ü,
                // hem türü kontrol eder hem de başarılıysa anında o türe dönüştürür (casting).
                if (kontrol is Button btn && btn.Image != null)
                {
                    kaydedilecekResim = btn.Image;
                    arkaPlanMi = false;
                }
                else if (kontrol is PictureBox pb && pb.Image != null)
                {
                    kaydedilecekResim = pb.Image;
                    arkaPlanMi = false;
                }
                else if (kontrol.BackgroundImage != null)
                {
                    kaydedilecekResim = kontrol.BackgroundImage;
                    arkaPlanMi = true;
                }

                // Topladığımız bilgileri sözlüğümüze (Dictionary) ekliyoruz.
                _kontrolKayitlari[kontrol] = new KontrolIlkHali
                {
                    OrijinalKonumBoyut = kontrol.Bounds,
                    OrijinalYaziBoyutu = kontrol.Font.Size,
                    OrijinalResim = kaydedilecekResim,
                    ArkaPlanResmiMi = arkaPlanMi
                };

                // Eğer kontrolün içinde başka kontroller varsa, metot kendini tekrar çağırır.
                if (kontrol.HasChildren)
                {
                    TumKontrolleriKaydet(kontrol.Controls);
                }
            }
        }

        // Yine özyinelemeli bir metot. Tüm kontrolleri gezer ve yeni boyutlarını, konumlarını ayarlar.
        private void AltKontrolleriUyarla(Control.ControlCollection controls, float genislikOrani, float yukseklikOrani)
        {
            foreach (Control kontrol in controls)
            {
                if (_kontrolKayitlari.TryGetValue(kontrol, out KontrolIlkHali ilkHali))
                {
                    // Orijinal değerleri oranlarla çarparak yeni değerleri buluyoruz.
                    int yeniX = (int)(ilkHali.OrijinalKonumBoyut.X * genislikOrani);
                    int yeniY = (int)(ilkHali.OrijinalKonumBoyut.Y * yukseklikOrani);
                    int yeniGenislik = (int)(ilkHali.OrijinalKonumBoyut.Width * genislikOrani);
                    int yeniYukseklik = (int)(ilkHali.OrijinalKonumBoyut.Height * yukseklikOrani);

                    kontrol.Bounds = new Rectangle(yeniX, yeniY, yeniGenislik, yeniYukseklik);

                    // Yazı tipini de orantılı olarak büyütüyoruz.
                    float yeniYaziBoyutu = ilkHali.OrijinalYaziBoyutu * yukseklikOrani;
                    if (yeniYaziBoyutu > 0)
                    {
                        kontrol.Font = new Font(kontrol.Font.FontFamily, yeniYaziBoyutu, kontrol.Font.Style);
                    }

                    // Eğer kontrolün bir resmi varsa, onu da yeniden boyutlandırıyoruz.
                    if (ilkHali.OrijinalResim != null && yeniGenislik > 0 && yeniYukseklik > 0)
                    {
                        Image yeniResim = ResmiYenidenBoyutlandir(ilkHali.OrijinalResim, yeniGenislik, yeniYukseklik);

                        // Resmi, kaydettiğimiz yere (Image veya BackgroundImage) geri atıyoruz.
                        if (ilkHali.ArkaPlanResmiMi)
                        {
                            kontrol.BackgroundImage = yeniResim;
                        }
                        else if (kontrol is Button btn)
                        {
                            btn.Image = yeniResim;
                        }
                        else if (kontrol is PictureBox pb)
                        {
                            pb.Image = yeniResim;
                        }
                    }
                }

                if (kontrol.HasChildren)
                {
                    AltKontrolleriUyarla(kontrol.Controls, genislikOrani, yukseklikOrani);
                }
            }
        }

        // Bu metot, bir resmi alıp, istenen yeni boyutlarda yüksek kalitede bir kopyasını oluşturur.
        private Image ResmiYenidenBoyutlandir(Image resim, int genislik, int yukseklik)
        {
            if (genislik <= 0 || yukseklik <= 0) return null;

            var hedefDikdortgen = new Rectangle(0, 0, genislik, yukseklik);
            var hedefResim = new Bitmap(genislik, yukseklik);

            hedefResim.SetResolution(resim.HorizontalResolution, resim.VerticalResolution);

            // 'using' bloğu, 'Graphics' nesnesi gibi kaynakları işi bittikten sonra
            // otomatik olarak temizler, bu da hafıza sızıntılarını önler. Çok önemli bir alışkanlık.
            using (var cizimAlani = Graphics.FromImage(hedefResim))
            {
                // Bu ayarlar, resmin kalitesini en üst seviyeye çıkarır, piksellenmeyi azaltır.
                cizimAlani.CompositingQuality = CompositingQuality.HighQuality;
                cizimAlani.InterpolationMode = InterpolationMode.HighQualityBicubic;
                cizimAlani.SmoothingMode = SmoothingMode.HighQuality;
                cizimAlani.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new System.Drawing.Imaging.ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    cizimAlani.DrawImage(resim, hedefDikdortgen, 0, 0, resim.Width, resim.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }
            return hedefResim;
        }
    }
}