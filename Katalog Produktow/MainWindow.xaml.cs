
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using KatalogProduktow;

namespace KatalogProduktow
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>(); // kolekcja jako POLE klasy - korzystają z niej konstruktor i wszystkie zdarzenia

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
                                                                                                               // DataContext określa źródło danych, z którego kontrolki pobierają informacje
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" }); DataContext = this;

            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });

            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 100, Ilosc = 2, Kategoria = "Elektronika" });




        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0) // || cena < 0 - Sprawdza zeby cena była prawidłowa i nie była ujemna
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii"; // ItemsSource to tablica string, więc SelectedItem jest stringiem (albo null)

            double wartoscZamowienia = cena * ilosc;

            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;
            }

            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł"; 
        }


        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;

            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2"); // Zamienia wartość liczbę na tekst typ. string
            IloscTextBox.Text = p.Ilosc.ToString();
        }


        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            double cena = double.Parse(CenaTextBox.Text); // TODO: TryParse jak w Oblicz
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

        }

        private void Zapisz(object sender, RoutedEventArgs e) //obiekt zawierający informacje o zdarzeniu
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;

            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)  // || cena < 0 - Sprawdza zeby cena była prawidłowa i nie była ujemna
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {

                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }
            string nazwa = NazwaTextBox.Text;

            p.Nazwa = nazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;

            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }
        

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik =
                    MessageBox.Show(
                        $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                        "Potwierdzenie",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranyProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
