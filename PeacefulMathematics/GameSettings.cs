using System.IO;

namespace MatematikOyunu
{
    // Bu 'static' bir sınıf. Amacı, oyunun ayarlarını programın her yerinden
    // kolayca erişilebilir kılmak. 'new GameSettings()' diye bir nesne oluşturmamıza gerek yok,
    // çünkü ayarlar tüm oyun için tek ve ortaktır.
    public static class GameSettings
    {
        // Sabit bir değişken (const). Ayar dosyasının adını burada tek bir yerden yönetiyoruz.
        // İlerde adını değiştirmek istersek, sadece bu satırı değiştirmemiz yeterli olur.
        private const string CONFIG_FILE_NAME = "game_config.txt";

        // Oyun işlemlerinin aktif olup olmadığını tutan property'ler.
        // Varsayılan olarak hepsi 'true' başlıyor, yani oyun ilk açıldığında tüm işlemler seçili gelsin.
        public static bool IsAdditionEnabled { get; set; } = true;
        public static bool IsSubtractionEnabled { get; set; } = true;
        public static bool IsMultiplicationEnabled { get; set; } = true;
        public static bool IsDivisionEnabled { get; set; } = true;

        // Ayarları dosyadan yükleyen metot.
        public static void Load()
        {
            // Dosyanın var olup olmadığını kontrol etmezsek program çöker. Bu önemli bir kontrol.
            if (!File.Exists(CONFIG_FILE_NAME))
            {
                return; // Dosya yoksa yapılacak bir şey yok, varsayılan değerler kullanılır.
            }

            try
            {
                // Dosyadaki tüm satırları bir dizi olarak oku.
                var satirlar = File.ReadAllLines(CONFIG_FILE_NAME);
                foreach (var satir in satirlar)
                {
                    // Her satırı '=' karakterinden bölerek anahtar ve değeri ayır.
                    // Örn: "Toplama=True" -> parcalar[0]="Toplama", parcalar[1]="True"
                    var parcalar = satir.Split('=');
                    if (parcalar.Length == 2)
                    {
                        string anahtar = parcalar[0];
                        bool deger = parcalar[1] == "True";

                        // Anahtara göre ilgili ayarı güncelle.
                        if (anahtar == "Toplama") IsAdditionEnabled = deger;
                        else if (anahtar == "Cikarma") IsSubtractionEnabled = deger;
                        else if (anahtar == "Carpma") IsMultiplicationEnabled = deger;
                        else if (anahtar == "Bolme") IsDivisionEnabled = deger;
                    }
                }
            }
            catch
            {
                // Eğer dosyayı okurken bir hata olursa (örn: dosya bozuksa),
                // programın çökmesini engelle. Varsayılan ayarlar zaten yüklü.
            }
        }

        // Mevcut ayarları dosyaya kaydeden metot.
        public static void Save()
        {
            try
            {
                // Ayarları "Anahtar=Değer" formatında bir metin listesine yazıyoruz.
                // Bu format, "1,0,1,0" formatına göre çok daha okunaklı.
                var satirlar = new string[]
                {
                    $"Toplama={IsAdditionEnabled}",
                    $"Cikarma={IsSubtractionEnabled}",
                    $"Carpma={IsMultiplicationEnabled}",
                    $"Bolme={IsDivisionEnabled}"
                };

                // Bu metin listesini dosyaya yaz. Dosya varsa üzerine yazar, yoksa oluşturur.
                File.WriteAllLines(CONFIG_FILE_NAME, satirlar);
            }
            catch
            {
                // Dosyaya yazarken bir hata olursa (örn: disk dolu, yazma izni yok),
                // programın çökmesini engelle. En kötü ihtimalle ayarlar kaydedilmemiş olur.
            }
        }
    }
}