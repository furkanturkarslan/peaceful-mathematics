// Dosya adı: SettingsForm.cs

using System;
using System.IO;
using System.Windows.Forms;

namespace MatematikOyunu
{
    // Bu form, kullanıcının oyun ayarlarını (işlem türleri) ve hile kodlarını yönettiği ekran.
    public partial class SettingsForm : Form
    {
        private FormBoyutlandirici _formScaler;

        // Kayıt dosyasının adını, ana menüdekiyle tutarlı olması için aynı isimde tanımlıyoruz.
        private const string PROGRESS_FILE_NAME = "progress.dat";

        public SettingsForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _formScaler = new FormBoyutlandirici(this);
        }

        // Form ilk yüklendiğinde bu metot çalışır.
        private void SettingsForm_Load(object sender, EventArgs e)
        {
            // Kayıtlı ayarları yükleyip arayüzdeki CheckBox'ları dolduruyoruz.
            LoadSettingsIntoUI();
        }

        // Ayarları GameSettings sınıfından okuyup CheckBox'lara yansıtan bir yardımcı metot.
        private void LoadSettingsIntoUI()
        {
            // Önce GameSettings'in dosyadan ayarları hafızaya yüklemesini sağlıyoruz.
            GameSettings.Load();

            // Sonra o ayarlara göre CheckBox'ların işaretli olup olmadığını ayarlıyoruz.
            chkTpl.Checked = GameSettings.IsAdditionEnabled;
            chkCkr.Checked = GameSettings.IsSubtractionEnabled;
            chkCrp.Checked = GameSettings.IsMultiplicationEnabled;
            chkBlm.Checked = GameSettings.IsDivisionEnabled;
        }

        // "Kaydet" butonuna tıklandığında çalışacak metot.
        private void btnApplyChanges_Click(object sender, EventArgs e)
        {
            // 1. Arayüzdeki CheckBox'ların durumunu GameSettings sınıfındaki değişkenlere aktar.
            GameSettings.IsAdditionEnabled = chkTpl.Checked;
            GameSettings.IsSubtractionEnabled = chkCkr.Checked;
            GameSettings.IsMultiplicationEnabled = chkCrp.Checked;
            GameSettings.IsDivisionEnabled = chkBlm.Checked;

            // 2. GameSettings'e bu yeni ayarları dosyaya yazmasını söyle.
            GameSettings.Save();

            MessageBox.Show("Ayarlar kaydedildi.", "Başarılı");
            this.Close(); // İşlem bittiğinde ayarlar formunu kapat.
        }

        // "Geri Dön" butonuna tıklandığında formu kapatır.
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}