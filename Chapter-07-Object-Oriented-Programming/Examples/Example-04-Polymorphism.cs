// Chapter 07 - Example 04
// Section: Polymorphism
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example04;

class Vehicle
{
    public virtual void Move()
    {
        Console.WriteLine("The vehicle is moving.");
    }
}


class Plane : Vehicle
{
    public override void Move()
    {
        Console.WriteLine("The plane is flying.");
    }
}

internal class Program
{
    static void Main()
    {
        Vehicle vehicle = new Vehicle();
        vehicle.Move();

        Vehicle plane = new Plane();   // a Plane used as a Vehicle
        plane.Move();
    }
}
