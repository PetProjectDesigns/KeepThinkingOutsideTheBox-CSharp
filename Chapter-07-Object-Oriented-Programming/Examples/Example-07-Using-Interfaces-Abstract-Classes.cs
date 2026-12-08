// Chapter 07 - Example 07
// Section: Using Interfaces & Abstract Classes
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example07;

abstract class Animal
{
    public abstract void Speak();
}


class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Meow!");
    }
}

internal class Program
{
    static void Main()
    {
        Animal animal = new Cat();
        animal.Speak();
    }
}
