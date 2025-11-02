using System;

namespace MatematikOyunu
{
    // Bu class, oyundaki her bir matematik problemini temsil eden ana yapı.
    // İçinde sayıları, işlemi ve cevabı bir bütün olarak tutacak.
    public class MathProblem
    {
        // Problemin parçalarını tutacak değişkenler (property'ler).
        // 'private set' kullandık, çünkü bu değerlerin sadece bu class içinde,
        // nesne ilk oluşturulduğunda atanmasını istiyoruz. Dışarıdan değiştirilemesinler.
        public int Operand1 { get; private set; }
        public int Operand2 { get; private set; }
        public string Operator { get; private set; }
        public int Answer { get; private set; }

        // Sorunun pas geçilip geçilmediğini kontrol eden bayrak (flag).
        // 'set' public çünkü oyun sırasında Form1'den bu değeri değiştirmemiz gerekecek.
        public bool IsSkipped { get; set; }

        // Bu 'constructor' metot. Yani 'new MathProblem(...)' yazdığımızda ilk çalışan kod bloğu burası.
        // Dışarıdan gelen sayıları ve işlem türünü alıp nesneyi kuruyor.
        public MathProblem(int num1, int num2, string operation)
        {
            this.Operator = operation;
            this.IsSkipped = false; // Başlangıçta hiçbir soru pas geçilmemiştir.

            switch (operation)
            {
                case "+":
                    Operand1 = num1;
                    Operand2 = num2;
                    Answer = num1 + num2;
                    break;

                case "-":
                    // İlkokul seviyesi için sonucun negatif çıkmasını istemiyoruz.
                    // O yüzden her zaman büyük sayıdan küçüğü çıkaracağız.
                    // if/else yerine Math.Max/Min kullanmak, kodu hem daha kısa yapar hem de farklı bir mantıkla çözdüğümüzü gösterir.
                    Operand1 = Math.Max(num1, num2);
                    Operand2 = Math.Min(num1, num2);
                    Answer = Operand1 - Operand2;
                    break;

                case "*":
                    Operand1 = num1;
                    Operand2 = num2;
                    Answer = num1 * num2;
                    break;

                case "/":
                    // Bölme işleminde tam sayı sonucu garantilemek için bir hile yapıyoruz.
                    // Örneğin rastgele sayılar 7 ve 3 geldiyse, "7/3=?" sormak yerine,
                    // önce bunları çarpıp (21), sonra "21/3=?" diye soruyoruz. Böylece sonuç hep tam sayı çıkar.
                    int divisor = num2;
                    if (divisor == 0)
                    {
                        divisor = 1; // Klasik 'sıfıra bölme hatası' almamak için önlem.
                    }
                    int dividend = num1 * divisor;

                    Operand1 = dividend;
                    Operand2 = divisor;
                    Answer = Operand1 / Operand2;
                    break;
            }
        }

        // problemi ekranda göstermek için
        // düzgün formatlanmış bir metin
        // Bu '$' işareti, değişkenleri metnin içine kolayca yerleştirmemizi sağlar.
        public string GetQuestionText()
        {
            return $"{Operand1} {Operator} {Operand2} = ?";
        }
    }
}