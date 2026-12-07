
using System.Windows;

namespace KatalogProduktow
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            double cena = Convert.ToDouble(CenaTextBox.Text);
            int ilosc = Convert.ToInt32(IloscTextBox.Text);

            if (cena < 0 || ilosc < 0)
            {
                WynikTextBlock.Text = "Podano niepoprawne wartości!";
                return;
            }

            double wartosc = cena * ilosc;

            WynikTextBlock.Text = "Wartość zamówienia: " + wartosc;
        }
    }
}
