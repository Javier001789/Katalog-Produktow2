
using System.Windows;

namespace KatalogProduktow
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[]
           {
                "Elektronika",
                "Odzież",
                "Książki",
                "Meble"
           };

            KategorieComboBox.SelectedIndex = 0;

        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(CenaTextBox.Text, out double cena))
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc))
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            double wartoscZamowienia = cena * ilosc;

            WynikTextBlock.Text = wartoscZamowienia.ToString();
        }
    }
}
