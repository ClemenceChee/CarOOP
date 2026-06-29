namespace CarOOP
{
    public class FlyingCar : Car
    {
        public FlyingCar(string make, string model, string vin, GloveBox gloveBox) : base(make, model, vin, gloveBox)
        {

        }
        public bool IsFlying { get; set; }
        public void FlyCar()
        {
            IsFlying = true;
        }
    }
}
