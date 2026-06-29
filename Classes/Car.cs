namespace CarOOP
{
    public class Car
    {   
        public Car(string make, string model, string vin, GloveBox gloveBox) 
        {
            this.Make = make;
            this.Model = model;
            this.VIN = vin;
            this.GloveBox = gloveBox;
        }

        public string Make { get; set; }
        public string Model { get; set; }
        private string VIN { get; set; }
        public int NoOfWheels { get; set; }
        public ColourEnum Colour { get; set; }
        public string ColourString => Colour.ToString();
        public string CarInfo => VIN;
        public GloveBox GloveBox { get; set; }
        public int GloveBoxVolume
        {
            get
            {
                if (GloveBox.DepthCm == 0 || GloveBox.WidthCm == 0 || GloveBox.HeightCm == 0)
                {
                    return 0;
                }
                else
                {
                    return GloveBox.DepthCm * GloveBox.WidthCm * GloveBox.HeightCm;
                }
            }
        }

        public bool IsCarStarted { get; set; } = false;
        public string CarSound { get; set; }
        public void StartCar()
        {
            IsCarStarted = true;
        }

        public void StopCar()
        {
            IsCarStarted = false;
        }
        
        public virtual void SetCarSound()
        {
            CarSound = "Brum";
        }
    }
}
