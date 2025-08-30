namespace SklepZModelami
{
    public class Model
    {
        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string Skala { get; set; } = "1:64";
        public decimal Cena { get; set; }
        public int DostepnaIlosc { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nazwa} (skala {Skala}) - {Cena:C} (dostępne: {DostepnaIlosc} szt.)";
        }
    }
}