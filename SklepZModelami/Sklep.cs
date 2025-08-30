using System;
using System.Collections.Generic;
using System.Linq;

namespace SklepZModelami
{
    public class Sklep
    {
        private List<Model> _modele = new();
        private readonly List<PozycjaKoszyka> _koszyk = new();

        public Sklep()
        {
            _modele = DaneStartowe.PobierzModele();
        }

        public void Uruchom()
        {
            bool czyKontynuowac = true;

            Console.WriteLine("Witamy w Sklepie z Modelami Samochodów!");
            Console.WriteLine("Naciśnij dowolny klawisz aby rozpocząć...");
            Console.ReadKey();

            while (czyKontynuowac)
            {
                WyswietlMenu();

                if (int.TryParse(Console.ReadLine(), out int wybor))
                {
                    switch (wybor)
                    {
                        case 1: WyswietlModele(); break;
                        case 2: DodajDoKoszyka(); break;
                        case 3: UsunZKoszyka(); break;
                        case 4: PokazKoszyk(); break;
                        case 5: FinalizujZakup(); break;
                        case 0:
                            czyKontynuowac = false;
                            Console.WriteLine("Dziękujemy za wizytę! Do zobaczenia!");
                            break;
                        default: Komunikat("Nieprawidłowy wybór!"); break;
                    }
                }
                else
                {
                    Komunikat("Nieprawidłowy wybór!");
                }
            }
        }
        
        private void WyswietlMenu()
        {
            Console.Clear();
            Console.WriteLine("=== SKLEP — MODELE SAMOCHODÓW ===");
            Console.WriteLine("1. Wyświetl produkty");
            Console.WriteLine("2. Dodaj produkt do koszyka");
            Console.WriteLine("3. Usuń produkt z koszyka");
            Console.WriteLine("4. Pokaż koszyk");
            Console.WriteLine("5. Finalizuj zakup");
            Console.WriteLine("0. Wyjdź");
            Console.WriteLine();
            Console.Write("Wybierz opcję: ");
        }

        private void WyswietlModele()
        {
            Console.Clear();
            Console.WriteLine("=== DOSTĘPNE MODELE ===\n");

            var dostepne = _modele.Where(m => m.DostepnaIlosc > 0).ToList();
            if (dostepne.Count == 0)
            {
                Console.WriteLine("Brak dostępnych modeli.");
            }
            else
            {
                foreach (var m in dostepne) Console.WriteLine(m);
            }

            Powrot();
        }

        private void DodajDoKoszyka()
        {
            Console.Clear();
            Console.WriteLine("=== DODAJ DO KOSZYKA ===\n");

            var dostepne = _modele.Where(m => m.DostepnaIlosc > 0).ToList();
            if (dostepne.Count == 0)
            {
                Komunikat("Brak dostępnych modeli!");
                return;
            }

            foreach (var m in dostepne) Console.WriteLine(m);
            Console.WriteLine();

            Console.Write("Podaj ID modelu: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Komunikat("Nieprawidłowe ID!");
                return;
            }

            var model = _modele.FirstOrDefault(m => m.Id == id && m.DostepnaIlosc > 0);
            if (model == null)
            {
                Komunikat("Model nie istnieje lub jest niedostępny!");
                return;
            }

            Console.Write($"Podaj ilość (dostępne: {model.DostepnaIlosc}): ");
            if (!int.TryParse(Console.ReadLine(), out int ilosc) || ilosc <= 0)
            {
                Komunikat("Nieprawidłowa ilość!");
                return;
            }

            int juzWKoszyku = _koszyk.Where(k => k.Model.Id == model.Id).Sum(k => k.Ilosc);
            int maksMozliwa = model.DostepnaIlosc - juzWKoszyku;
            if (maksMozliwa <= 0 || ilosc > maksMozliwa)
            {
                Komunikat($"Niewystarczająca ilość! Możesz dodać maksymalnie {Math.Max(0, maksMozliwa)} szt.");
                return;
            }

            var pozycja = _koszyk.FirstOrDefault(k => k.Model.Id == model.Id);
            if (pozycja == null)
                _koszyk.Add(new PozycjaKoszyka { Model = model, Ilosc = ilosc });
            else
                pozycja.Ilosc += ilosc;

            Komunikat($"Dodano {ilosc} x {model.Nazwa} do koszyka!");
        }

        private void UsunZKoszyka()
        {
            Console.Clear();
            Console.WriteLine("=== USUŃ Z KOSZYKA ===\n");

            if (_koszyk.Count == 0)
            {
                Komunikat("Koszyk jest pusty!");
                return;
            }

            for (int i = 0; i < _koszyk.Count; i++)
                Console.WriteLine($"{i + 1}. {_koszyk[i]}");

            Console.WriteLine();
            Console.Write("Podaj numer pozycji do usunięcia: ");
            if (!int.TryParse(Console.ReadLine(), out int numer) || numer < 1 || numer > _koszyk.Count)
            {
                Komunikat("Nieprawidłowy numer pozycji!");
                return;
            }

            Console.Write("Podaj ilość do usunięcia (lub większą/równą, aby usunąć całą pozycję): ");
            if (!int.TryParse(Console.ReadLine(), out int ilosc) || ilosc <= 0)
            {
                Komunikat("Nieprawidłowa ilość!");
                return;
            }

            var pozycja = _koszyk[numer - 1];
            if (ilosc >= pozycja.Ilosc)
            {
                _koszyk.RemoveAt(numer - 1);
                Komunikat($"Usunięto pozycję: {pozycja.Model.Nazwa}");
            }
            else
            {
                pozycja.Ilosc -= ilosc;
                Komunikat($"Zmieniono ilość: {pozycja.Model.Nazwa} – teraz {pozycja.Ilosc} szt.");
            }
        }

        private void PokazKoszyk()
        {
            Console.Clear();
            Console.WriteLine("=== ZAWARTOŚĆ KOSZYKA ===\n");

            if (_koszyk.Count == 0)
            {
                Console.WriteLine("Koszyk jest pusty!");
            }
            else
            {
                foreach (var p in _koszyk) Console.WriteLine(p);
                Console.WriteLine();
                decimal razem = _koszyk.Sum(p => p.WartoscCalkowita);
                Console.WriteLine($"ŁĄCZNA WARTOŚĆ: {razem:C}");
            }

            Powrot();
        }

        private void FinalizujZakup()
        {
            Console.Clear();
            Console.WriteLine("=== FINALIZACJA ZAKUPU ===\n");

            if (_koszyk.Count == 0)
            {
                Komunikat("Koszyk jest pusty! Nie można sfinalizować zakupu.");
                return;
            }

            Console.WriteLine("PODSUMOWANIE:");
            foreach (var p in _koszyk) Console.WriteLine(p);
            decimal laczna = _koszyk.Sum(p => p.WartoscCalkowita);
            Console.WriteLine($"\nŁĄCZNA KWOTA: {laczna:C}\n");

            Console.Write("Czy chcesz sfinalizować zakup? (t/n): ");
            var potw = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (potw == "t" || potw == "tak" || potw == "y" || potw == "yes")
            {
                foreach (var p in _koszyk)
                {
                    var model = _modele.First(m => m.Id == p.Model.Id);
                    model.DostepnaIlosc -= p.Ilosc;
                    if (model.DostepnaIlosc < 0) model.DostepnaIlosc = 0;
                }

                _koszyk.Clear();
                Komunikat("✅ Zakup został sfinalizowany! Dziękujemy za zakupy.");
            }
            else
            {
                Komunikat("Zakup anulowany.");
            }
        }
        
        private static void Komunikat(string msg)
        {
            Console.WriteLine(msg);
            Console.WriteLine("Naciśnij dowolny klawisz aby wrócić...");
            Console.ReadKey();
        }

        private static void Powrot()
        {
            Console.WriteLine();
            Console.WriteLine("Naciśnij dowolny klawisz aby wrócić do menu...");
            Console.ReadKey();
        }
    }
}
