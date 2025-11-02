using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MatematikOyunu
{
    // Bu form, oyun sonunda elde edilen en yüksek skorları listelemek için kullanılır.
    public partial class ScoreboardForm : Form
    {
        // Formu orantılı olarak yeniden boyutlandıran yardımcı sınıfımız.
        private FormBoyutlandirici _formScaler;

        // Form ilk oluşturulduğunda çalışan metot (constructor).
        public ScoreboardForm()
        {
            InitializeComponent();

            // Formun yeniden çizim sırasında titreşmesini (flicker) engellemek için bu ayarı açıyoruz.
            this.DoubleBuffered = true;

            // Boyutlandırıcı sınıfımızı bu form için oluşturup aktif hale getiriyoruz.
            _formScaler = new FormBoyutlandirici(this);
        }

        // Bu metot, Form1'den gelen skor listesini alıp ekrandaki ListBox'ı doldurur.
        // 'public' olarak tanımlandı, çünkü bu metoda başka formlardan (Form1 gibi) erişmemiz gerekiyor.
        public void PopulateScoreList(List<ScoreRecord> scoreData)
        {
            // ListBox'ı doldurmadan önce, içinde olası eski verileri temizlemek önemlidir.
            // Yoksa liste her açıldığında skorlar tekrar tekrar eklenirdi.
            lstSkorlar.Items.Clear();

            // Gelen skor listesindeki her bir 'ScoreRecord' nesnesi için döngü kuruyoruz.
            foreach (var record in scoreData)
            {
                // Her bir nesneyi doğrudan ListBox'a ekliyoruz.
                // Ekranda nasıl görüneceğini (örn: "Furkan - 150 Puan") ScoreRecord sınıfının içindeki
                // 'ToString()' metodu sayesinde ListBox otomatik olarak ayarlar.
                lstSkorlar.Items.Add(record);
            }
        }

        // "Kapat" butonuna tıklandığında bu metot çalışır.
        private void btnClose_Click(object sender, EventArgs e)
        {
            // 'this.Close()' komutu, mevcut formu (yani bu skor tablosunu) kapatır
            // ve kontrolü onu açan forma (ana menü veya oyun ekranı) geri verir.
            this.Close();
        }
    }
}