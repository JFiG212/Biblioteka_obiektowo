using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka
{
    public class Ksiazka
    {
        public string tytul { get; set; }
        public Autor autor { get; set; }
        public bool czyWypozyczona { get; set; }

        public Ksiazka(string tytul, Autor autor)
        {
            this.tytul = tytul;
            this.autor = autor;
            this.czyWypozyczona = false;
        }
        public override string ToString()
        {
            return $"Tytuł: {tytul}, Autor: {autor}, Czy wypożyczona: {czyWypozyczona}";
        }
    }
}
