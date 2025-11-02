// Yeni dosya adı: SaydamMetinKutusu.cs

using System.Windows.Forms;
using System.Drawing;

namespace MatematikOyunu
{
    // Standart TextBox'ın arkaplanı şeffaf olmuyor. Bu yüzden TextBox sınıfından
    // miras alarak kendi özel, şeffaf versiyonumuzu yazıyoruz.
    public class SaydamMetinKutusu : TextBox
    {
        public SaydamMetinKutusu()
        {
            // Kontrolün şeffaf arkaplanları desteklemesini sağlıyoruz.
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Opaque, false);
            this.BackColor = Color.Transparent;
        }

        // Bu metodu 'override' ederek (ezerek), TextBox'ın normalde yaptığı
        // arkaplanı boyama işlemini iptal ediyoruz. Metodun içini boş bırakınca,
        // hiçbir şey çizmiyor ve arkasındaki her şey olduğu gibi görünüyor.
        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Hiçbir şey yapma.
        }
    }
}