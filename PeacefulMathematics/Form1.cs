using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.VisualBasic;
using MatematikOyunu.Properties;

namespace MatematikOyunu
{
    public partial class Form1 : Form
    {
        private FormBoyutlandirici _formScaler;
        Random rastgele = new Random();
        List<MathProblem> soruHavuzu;
        List<MathProblem> pasGecilenSorular;
        MathProblem mevcutSoru;
        int mevcutSeviye, mevcutSoruIndex, dogruSayisi, yanlisSayisi;
        const int TOPLAM_SORU_SAYISI = 20;
        int toplamSure, kalanSure, seviyePuani, toplamOyunPuani;
        private const string PROGRESS_FILE_NAME = "progress.dat";
        private List<ScoreRecord> skorListesi;
        private const string SCORE_FILE_NAME = "scores.json";

        public Form1(int baslangicSeviyesi)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _formScaler = new FormBoyutlandirici(this);
            mevcutSeviye = baslangicSeviyesi;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GameSettings.Load();
            SkorlariYukle();
            OyunuBaslat(mevcutSeviye);
        }

        void OyunuBaslat(int seviye)
        {
            timerSeviye.Stop();
            mevcutSeviye = seviye; dogruSayisi = 0; yanlisSayisi = 0; mevcutSoruIndex = 0; seviyePuani = 0;
            soruHavuzu = new List<MathProblem>(); pasGecilenSorular = new List<MathProblem>();
            if (seviye == 1) { toplamOyunPuani = 0; }
            YildizlariSifirla();
            List<string> aktifIslemler = new List<string>();
            if (GameSettings.IsAdditionEnabled) aktifIslemler.Add("+"); if (GameSettings.IsSubtractionEnabled) aktifIslemler.Add("-"); if (GameSettings.IsMultiplicationEnabled) aktifIslemler.Add("*"); if (GameSettings.IsDivisionEnabled) aktifIslemler.Add("/");
            if (aktifIslemler.Count == 0) { aktifIslemler.Add("+"); }
            for (int i = 0; i < TOPLAM_SORU_SAYISI; i++) { int sayi1 = 0, sayi2 = 0; string islem = aktifIslemler[rastgele.Next(0, aktifIslemler.Count)]; switch (seviye) { case 1: sayi1 = rastgele.Next(1, 10); sayi2 = rastgele.Next(1, 10); break; case 2: sayi1 = rastgele.Next(10, 50); sayi2 = rastgele.Next(10, 50); break; case 3: sayi1 = rastgele.Next(10, 100); sayi2 = rastgele.Next(10, 100); break; case 4: sayi1 = rastgele.Next(2, 11); sayi2 = rastgele.Next(2, 11); break; case 5: sayi1 = rastgele.Next(10, 51); sayi2 = rastgele.Next(10, 51); break; default: sayi1 = rastgele.Next(10, 101); sayi2 = rastgele.Next(10, 101); break; } soruHavuzu.Add(new MathProblem(sayi1, sayi2, islem)); }
            switch (seviye) { case 1: toplamSure = 90; break; case 2: toplamSure = 120; break; case 3: toplamSure = 140; break; case 4: toplamSure = 180; break; case 5: toplamSure = 210; break; default: toplamSure = 240; break; }
            kalanSure = toplamSure;
            timerSeviye.Start();
            SıradakiSoruyuGoster();
        }

        private void timerSeviye_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            if (kalanSure >= 0)
            {
                lblZaman.Text = $"Süre: {kalanSure}";
            }
            if (kalanSure < 0)
            {
                timerSeviye.Stop();
                MessageBox.Show("Süreniz doldu!");
                OyunuBaslat(mevcutSeviye);
            }
        }


        void ArayuzuGuncelle() { lblSeviye.Text = $"Seviye: {mevcutSeviye}"; lblSkor.Text = $"DOGRU: {dogruSayisi} / YANLIS: {yanlisSayisi}"; int gecerliSoruIndex = Math.Min(mevcutSoruIndex, TOPLAM_SORU_SAYISI - 1); int mevcutBlok = (gecerliSoruIndex / 5) + 1; int soruNoInBlok = (gecerliSoruIndex % 5) + 1; lblBlok.Text = $"Blok: {mevcutBlok} / 4"; lblSoruSayac.Text = $"Soru: {soruNoInBlok} / 5"; }
        void SeviyeyiBitir() { timerSeviye.Stop(); seviyePuani += kalanSure; toplamOyunPuani += seviyePuani; if (dogruSayisi >= 11) { YildizlariGoster(dogruSayisi); if (mevcutSeviye < 6) { MessageBox.Show($"Bravo, {mevcutSeviye}. seviyeyi bitirdin!", "Yeni Seviye Açıldı!"); mevcutSeviye++; SeviyeyiKaydet(mevcutSeviye); OyunuBaslat(mevcutSeviye); } else { MessageBox.Show($"BRAVO! OYUNU BİTİRDİN!\n\nToplam Puanın: {toplamOyunPuani}", "TEBRİKLER ŞAMPİYON ÇOCUK!"); YeniSkorEkle(toplamOyunPuani); if (File.Exists(PROGRESS_FILE_NAME)) { File.Delete(PROGRESS_FILE_NAME); } this.Close(); } } else { MessageBox.Show($"Üzgünüm, {mevcutSeviye}. seviyeyi geçemedin. Lütfen tekrar dene", "Başaramadın!"); OyunuBaslat(mevcutSeviye); } }
        void YildizlariSifirla() { pbYildiz1.Image = Resources.yildiz_bos; pbYildiz2.Image = Resources.yildiz_bos; pbYildiz3.Image = Resources.yildiz_bos; }
        void YildizlariGoster(int dogruSayisi) { if (dogruSayisi >= 11 && dogruSayisi <= 15) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_bos; pbYildiz3.Image = Resources.yildiz_bos; } else if (dogruSayisi >= 16 && dogruSayisi <= 18) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_dolu; pbYildiz3.Image = Resources.yildiz_bos; } else if (dogruSayisi >= 19) { pbYildiz1.Image = Resources.yildiz_dolu; pbYildiz2.Image = Resources.yildiz_dolu; pbYildiz3.Image = Resources.yildiz_dolu; } }
        private void CevabiKontrolEt() { if (!int.TryParse(txtCevap.Text, out int kullaniciCevabi)) { return; } if (kullaniciCevabi == mevcutSoru.Answer) { dogruSayisi++; seviyePuani += 10; } else { yanlisSayisi++; } mevcutSoruIndex++; SıradakiSoruyuGoster(); }
        private void txtCevap_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { CevabiKontrolEt(); e.SuppressKeyPress = true; } }
        private void btnAnaMenu_Click(object sender, EventArgs e) { timerSeviye.Stop(); DialogResult result = MessageBox.Show("Sessiz Ol! Yumak uyanmasın.\nBu yol Ana Menü'ye gider ve seviye sıfırlanır!", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); if (result == DialogResult.Yes) { this.Close(); } else { timerSeviye.Start(); } }
        private void btnAyarlar_Click(object sender, EventArgs e) { timerSeviye.Stop(); var ayarlar = new SettingsForm(); ayarlar.ShowDialog(); timerSeviye.Start(); }
        private void btnPas_Click(object sender, EventArgs e) { if (mevcutSoru.IsSkipped) { yanlisSayisi++; } else { mevcutSoru.IsSkipped = true; pasGecilenSorular.Add(mevcutSoru); } mevcutSoruIndex++; SıradakiSoruyuGoster(); }
        private void btnSkorlar_Click(object sender, EventArgs e) { timerSeviye.Stop(); var skorlar = new ScoreboardForm(); skorlar.PopulateScoreList(skorListesi); skorlar.ShowDialog(); timerSeviye.Start(); }
        void SıradakiSoruyuGoster() { ArayuzuGuncelle(); if (mevcutSoruIndex >= TOPLAM_SORU_SAYISI && pasGecilenSorular.Count == 0) { SeviyeyiBitir(); return; } if (mevcutSoruIndex >= TOPLAM_SORU_SAYISI) { mevcutSoru = pasGecilenSorular[0]; pasGecilenSorular.RemoveAt(0); } else { mevcutSoru = soruHavuzu[mevcutSoruIndex]; } lblSoru.Text = mevcutSoru.GetQuestionText(); txtCevap.Clear(); txtCevap.Focus(); }
        void SeviyeyiKaydet(int seviye) { try { File.WriteAllText(PROGRESS_FILE_NAME, seviye.ToString()); } catch { } }
        void SkorlariYukle() { if (File.Exists(SCORE_FILE_NAME)) { try { string json = File.ReadAllText(SCORE_FILE_NAME); skorListesi = JsonConvert.DeserializeObject<List<ScoreRecord>>(json); } catch { skorListesi = new List<ScoreRecord>(); } } else { skorListesi = new List<ScoreRecord>(); } }
        void SkorlariKaydet() { try { string json = JsonConvert.SerializeObject(skorListesi, Formatting.Indented); File.WriteAllText(SCORE_FILE_NAME, json); } catch { } }
        void YeniSkorEkle(int puan) { string oyuncuAdi = Interaction.InputBox("...", "Yeni Yüksek Skor!", "Oyuncu"); if (string.IsNullOrWhiteSpace(oyuncuAdi)) { oyuncuAdi = "İsimsiz Kahraman"; } skorListesi.Add(new ScoreRecord { PlayerName = oyuncuAdi, Points = puan }); skorListesi = skorListesi.OrderByDescending(s => s.Points).Take(10).ToList(); SkorlariKaydet(); }
    }
}