using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteka
{
    public abstract class Osoba
    {
        public string imie;

        public Osoba(string imie)
        {
            this.imie = imie;
        }
    }
}
