namespace CarOOP
{
    public class SportsCar : Car
    {
        public SportsCar(string make, string model, string vin, GloveBox gloveBox, bool convertible) : base(make, model, vin, gloveBox)
        {
            Convertible = convertible;
        }
        public bool Convertible { get; set; }

    }
}
