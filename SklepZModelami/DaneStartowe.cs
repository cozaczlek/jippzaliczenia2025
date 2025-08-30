using System.Collections.Generic;

namespace SklepZModelami
{
    
    public static class DaneStartowe
    {
        public static List<Model> PobierzModele() => new()
        {
            new Model { Id = 1, Nazwa = "Nissan Skyline GT-R (R34)", Skala = "1:64", Cena = 12.99m, DostepnaIlosc = 30 },
            new Model { Id = 2, Nazwa = "Lamborghini Aventador", Skala = "1:24", Cena = 79.99m, DostepnaIlosc = 10 },
            new Model { Id = 3, Nazwa = "Ford Mustang GT", Skala = "1:18", Cena = 149.99m, DostepnaIlosc = 5  },
            new Model { Id = 4, Nazwa = "Ferrari 488 GTB", Skala = "1:43", Cena = 39.99m, DostepnaIlosc = 16 },
            new Model { Id = 5, Nazwa = "Porsche 911 GT3", Skala = "1:64", Cena = 14.99m, DostepnaIlosc = 25 },
            new Model { Id = 6, Nazwa = "Maisto Jeep Wrangler Rubicon",  Skala = "1:27", Cena = 69.90m, DostepnaIlosc = 12 },
            new Model { Id = 7, Nazwa = "Mercedes-AMG GT R", Skala = "1:43", Cena = 42.90m, DostepnaIlosc = 9  },
            new Model { Id = 8, Nazwa = "Volkswagen Golf GTI VI",  Skala = "1:24", Cena = 89.90m, DostepnaIlosc = 8  },
        };
    }
}