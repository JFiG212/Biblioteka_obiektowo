using Biblioteka;

Console.WriteLine("Hello, World!");
//Klasa Osoba nie można utworzyć obiektu imie
//Klasa Czytelnik 1. Pole do liczenia czytelników
//2 numeridentyfikacyjny
//3 książkiwypożyczone((list)[])
// Książka - tytuł,autor,czy wypożyczona
// Biblioteka -czytelnicy [], książki []
//Osoba osoba = new Osoba("Jan");
Czytelnik czytelnik = new Czytelnik("Jan");
czytelnik.wypiszinformacje();
Ksiazka ksiazkalalka = new Ksiazka("Lalka", new Autor("Boleslaw"));
Ksiazka ksiazkaPanTadeusz = new Ksiazka("Pan Tadeusz", new Autor("Adam"));
Ksiazka ksiazkaPotop = new Ksiazka("Potop", new Autor("Henryk"));

czytelnik.wypozyczksiazke(ksiazkalalka);
czytelnik.wypiszinformacje();
czytelnik.wypozyczksiazke(ksiazkaPanTadeusz);
czytelnik.wypozyczksiazke(ksiazkaPanTadeusz);
czytelnik.wypiszinformacje();
Bibliotekaa biblioteka = new Bibliotekaa();
biblioteka.dodajksiazke(ksiazkalalka);
biblioteka.dodajksiazke(ksiazkaPanTadeusz);
biblioteka.dodajksiazke(ksiazkaPotop);
Console.WriteLine("Dostępne książki w bibliotece:");
biblioteka.wypiszksiazkidostepne();
