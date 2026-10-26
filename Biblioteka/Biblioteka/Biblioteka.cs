using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka
{
    public class Bibliotekaa

    {
        public List<Ksiazka> ksiazkalist { get; set; }
        public List<Czytelnik> czytelnicylist { get; set; }
        public Bibliotekaa()
        {
            ksiazkalist = new List<Ksiazka>();
            czytelnicylist = new List<Czytelnik>();
        }
        public void dodajksiazke(Ksiazka ksiazka)
        {
            ksiazkalist.Add(ksiazka);
        }
        public void dodajczytelnika(Czytelnik czytelnik)
        {
            if (czytelnicylist.Contains(czytelnik))
            {
                Console.WriteLine("Czytelnik o tym numerze identyfikacyjnym już istnieje.");
            }
            else
            {
                czytelnicylist.Add(czytelnik);
            }
        }
        public void wypiszksiazkidostepne()
        {
            Console.WriteLine("Dostępne książki:");
            foreach (Ksiazka ksiazka in ksiazkalist)
            {
                if (ksiazka.czyWypozyczona == false)
                {
                    Console.WriteLine(ksiazka.ToString());
                }
            }
        }
    }
}
