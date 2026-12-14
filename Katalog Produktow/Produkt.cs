using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt
    {
        public string Nazwa { get; set; } = "";
        private double cena;
        public double Cena
        {
            get { return cena; }
            set { cena = value < 0 ? 0 : value; } // cena nie może być ujemna - ujemną zamieniamy na 0
        }
        public int Ilosc { get; set; }

        public string Kategoria { get; set; } = "";

        /*public override string ToString() // tak produkt wyświetli się na liście (dopóki nie zrobimy szablonu)
        {
            return $"{Nazwa} ({Kategoria}): {Cena:F2} zł, ilość: {Ilosc}";  /* DataTemplate zastępuje domyślne wyświetlanie przez ToString() 
        }
        */
    }
}
