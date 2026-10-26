using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka
{
    public class Czytelnik : Osoba
    {
        private static int licznikczytelnikow;
        private int numeridentyfikacyjny;
        private List<Ksiazka> ksiazkiwypozyczone;

        public Czytelnik(string imie) : base(imie)
        {
            licznikczytelnikow++;
            numeridentyfikacyjny = licznikczytelnikow;
            ksiazkiwypozyczone = new List<Ksiazka>();
        }
        public void wypozyczksiazke(Ksiazka ksiazka)
        {
            if(ksiazka.czyWypozyczona == true)
            {
                Console.WriteLine("Książka jest już wypożyczona.");
            }
            else
            {
                ksiazkiwypozyczone.Add(ksiazka);
                ksiazka.czyWypozyczona = true;
                Console.WriteLine();
            }
        }
        public void zwrocKsiazke(Ksiazka ksiazka)
        {
            if (ksiazkiwypozyczone.Contains(ksiazka))
            {
                ksiazkiwypozyczone.Remove(ksiazka);
                ksiazka.czyWypozyczona = false;
                Console.WriteLine("Książka została zwrócona.");
            }
            else
            {
                Console.WriteLine("Nie posiadasz tej książki.");
            }
        }
        public void oddajwszystkieksiazki()
        {
            foreach (Ksiazka ksiazka in ksiazkiwypozyczone)
            {
                ksiazka.czyWypozyczona = false;
            }
            ksiazkiwypozyczone.Clear();
            Console.WriteLine("Wszystkie książki zostały zwrócone.");
        }

        public void wypiszinformacje()
        {
            Console.WriteLine("Imie: " + imie);
            Console.WriteLine("Numer identyfikacyjny: " + numeridentyfikacyjny);
            Console.WriteLine("Liczba wypożyczonych książek: ");

            foreach (Ksiazka ksiazka in ksiazkiwypozyczone)
            {
                Console.WriteLine(ksiazka.ToString());
            }
        }
    }
}