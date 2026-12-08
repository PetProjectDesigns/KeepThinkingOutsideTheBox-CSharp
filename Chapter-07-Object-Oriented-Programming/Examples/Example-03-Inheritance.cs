// Chapter 07 - Example 03
// Section: Inheritance
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example03;

class Vehicle
{
    public int speed;

    public void Drive()
    {
        Console.WriteLine("Driving at " + speed + " km/h");
    }
}


// Inherits from Vehicle
class SportsCar : Vehicle
{
    public void TurboBoost()
    {
        speed += 50;
    }
}

internal class Program
{
    static void Main()
    {
        SportsCar car = new SportsCar();
        car.speed = 100;
        car.TurboBoost();
        car.Drive();
    }
}
