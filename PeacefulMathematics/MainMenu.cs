// Dosya adı: MainMenu.cs

using System;
using System.IO;
using System.Windows.Forms;

namespace MatematikOyunu
{
    public partial class MainMenu : Form
    {
        private FormBoyutlandirici _formScaler;
        private const string PROGRESS_FILE_NAME = "progress.dat";

        public MainMenu()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _formScaler = new FormBoyutlandirici(this);
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            UpdateContinueButtonState();
        }

        private void UpdateContinueButtonState()
        {
            btnDevamEt.Enabled = File.Exists(PROGRESS_FILE_NAME);
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            if (File.Exists(PROGRESS_FILE_NAME))
            {
                File.Delete(PROGRESS_FILE_NAME);
            }
            LaunchGameScreen(1);
        }

        private void ResumeButton_Click(object sender, EventArgs e)
        {
            int startingLevel = 1;
            try
            {
                string levelText = File.ReadAllText(PROGRESS_FILE_NAME);
                startingLevel = Convert.ToInt32(levelText);
            }
            catch
            {
                startingLevel = 1;
            }
            LaunchGameScreen(startingLevel);
        }

        // --- DÜZELTİLMİŞ METOT ---
        private void SettingsButton_Click(object sender, EventArgs e)
        {
            // 'AyarlarEkrani' yerine doğru sınıf adı olan 'SettingsForm' kullanılıyor.
            var settingsScreen = new SettingsForm();
            settingsScreen.ShowDialog();
            UpdateContinueButtonState();
        }

        private void LaunchGameScreen(int level)
        {
            // Oyun formunun adı 'Form1' olduğu için burada 'new Form1(level)' yazıyoruz.
            var gameWindow = new Form1(level);

            this.Hide();
            gameWindow.ShowDialog();
            this.Show();
            UpdateContinueButtonState();
        }
    }
}