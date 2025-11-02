using System;
using System.IO; // Dosya işlemleri için bu kütüphane gerekli!
using System.Windows.Forms;

namespace MatematikOyunu
{
    internal static class Program
    {
        // Kayıt dosyasının adını burada da tanımlıyoruz ki ana menü ile tutarlı olsun.
        private const string PROGRESS_FILE_NAME = "progress.dat";

        // Main metodu, 'string[] args' parametresi sayesinde komut satırı argümanlarını alabilir.
        [STAThread]
        static void Main(string[] args)
        {
            // --- HİLE KODU KONTROLÜ ---
            // Komut satırından tam olarak 2 argüman mı geldi? (Örn: "open", "3")
            if (args.Length == 2)
            {
                // İlk argüman, büyük/küçük harf duyarsız olarak "open" mı?
                if (args[0].ToLower() == "open")
                {
                    string seviyeParametresi = args[1].ToLower();
                    int hedefSeviye = 0;

                    // İkinci argümanı ("x") kontrol et
                    switch (seviyeParametresi)
                    {
                        case "2": hedefSeviye = 2; break;
                        case "3": hedefSeviye = 3; break;
                        case "4": hedefSeviye = 4; break;
                        case "5": hedefSeviye = 5; break;
                        case "all": hedefSeviye = 6; break; // "all" demek, son seviyeyi açmak demektir.
                    }

                    // Eğer geçerli bir seviye parametresi bulunduysa...
                    if (hedefSeviye > 0)
                    {
                        // Kayıt dosyasını oluştur veya üzerine yaz.
                        try
                        {
                            File.WriteAllText(PROGRESS_FILE_NAME, hedefSeviye.ToString());
                        }
                        catch { /* Hata olursa sessiz kal, program normal başlasın */ }
                    }
                }
            }

            // --- NORMAL OYUN BAŞLANGICI ---
            // Hile kodu uygulansa da uygulanmasa da, oyun her zaman normal şekilde başlar.
            // Ana menü, kayıt dosyasını kontrol edip doğru seviyeden başlayacaktır.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenu());
        }
    }
}