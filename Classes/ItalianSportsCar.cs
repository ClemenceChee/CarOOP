namespace CarOOP
{
    public class ItalianSportsCar : SportsCar
    {
        public ItalianSportsCar(string make, string model, string vin, GloveBox gloveBox, bool convertible) : base(make, model, vin, gloveBox, convertible)
        {

        }
        public override void SetCarSound()
        {
            CarSound = "Purrrrrrr";
        }
    }
}
