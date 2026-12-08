// Chapter 07 - Example 06
// Section: Using Interfaces & Abstract Classes
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example06;

interface IAnimal
{
    void Speak();
}


class Dog : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Woof!");
    }
}

internal class Program
{
    static void Main()
    {
        IAnimal animal = new Dog();
        animal.Speak();
    }
}
