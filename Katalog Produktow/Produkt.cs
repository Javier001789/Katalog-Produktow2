using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel; 

namespace KatalogProduktow
{
    public class Produkt : INotifyPropertyChanged
    {
        private string nazwa = "";
        public string Nazwa
        {
            get { return nazwa; }
            set
            {
                nazwa = value;
                Zmiana(nameof(Nazwa)); // WPF otrzymuje powiadomienie po zmianie nazwy
            }
        }
        private double cena;

        public double Cena
        {
            get { return cena; }
            set
            {
                cena = value < 0 ? 0 : value; // cena nie może być ujemna - ujemną zamieniamy na 0
                Zmiana(nameof(Cena));
            }
        }
        private int ilosc;

        public int Ilosc
        {
            get { return ilosc; }
            set
            {
                ilosc = value < 0 ? 0 : value;
                Zmiana(nameof(Ilosc));
            }
        }

        public string Kategoria { get; set; } = "";
        public event PropertyChangedEventHandler? PropertyChanged; //to zdarzenie które informuje WPF o zmianie właściwości obiektu Produkt. Dzięki temu interfejs aktualizuje wyświetlane dane

        private void Zmiana(string nazwaWlasciwosci) // metoda wysyłająca powiadomienie o zmianie właściwości
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwaWlasciwosci));// Powiadamia WPF że właściwość nazwaWlasciwosci w tym obiekcie uległa zmianie.
        }

        /*public override string ToString() // tak produkt wyświetli się na liście (dopóki nie zrobimy szablonu)
        {
            return $"{Nazwa} ({Kategoria}): {Cena:F2} zł, ilość: {Ilosc}";  /* DataTemplate zastępuje domyślne wyświetlanie przez ToString() 
        }
        */
    }
}
