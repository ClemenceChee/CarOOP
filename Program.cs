using CarOOP;

GloveBox glovebox = new GloveBox()
{
    WidthCm = 10,
    HeightCm = 10,
    DepthCm = 10,
};

ItalianSportsCar aewinsCar = new ItalianSportsCar("Lambo", "Countache", "VIN1238189189381", glovebox, true);
SportsCar connorsCar = new SportsCar("Lambo", "Merci", "VIN891839182391", glovebox, true);
Car alexasCar = new Car("Nissan", "GTR", "VIN8912839127", glovebox);


connorsCar.SetCarSound();
aewinsCar.SetCarSound();
alexasCar.SetCarSound();

alexasCar.StopCar();
connorsCar.StopCar();
aewinsCar.StopCar();


Console.WriteLine(connorsCar.CarSound);
Console.WriteLine(aewinsCar.CarSound);
Console.WriteLine(alexasCar.CarSound);

Console.ReadLine();

