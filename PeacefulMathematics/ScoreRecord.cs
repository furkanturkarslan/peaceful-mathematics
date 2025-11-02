namespace MatematikOyunu
{
    // Bu class, skor tablosundaki her bir satırı temsil ediyor.
    // Oyuncunun adını ve aldığı puanı bir arada tutmak için kullanışlı bir yapı.
    public class ScoreRecord
    {
        // Oyuncunun adını saklamak için bir string property.
        public string PlayerName { get; set; }

        // Oyuncunun toplam puanını saklamak için bir integer property.
        public int Points { get; set; }

        // Bu metot, C#'taki en temel 'Object' sınıfından geliyor ve biz onu "ezerek" (override)
        // kendimize göre değiştiriyoruz.
        // Sebebi: Bu nesneyi bir ListBox'a veya ekrana yazdırmaya çalıştığımızda anlamsız olmasın diye kalıp oturtuyoruz.
        public override string ToString()
        {
            return $"{PlayerName} - {Points} Puan";
        }
    }
}