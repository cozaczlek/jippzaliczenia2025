namespace SklepZModelami
{
   
    public class PozycjaKoszyka
    {
        public Model Model { get; set; } = new Model();
        public int Ilosc { get; set; }
        public decimal WartoscCalkowita => Model.Cena * Ilosc;

        public override string ToString()
        {
            return $"{Model.Nazwa} (skala {Model.Skala}) x{Ilosc} = {WartoscCalkowita:C}";
        }
    }
}