// Chapter 07 - Example 18
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example18;

class Parent
{
    public virtual void Display()
    {
        Console.WriteLine("Parent Display");
    }
}


class Child : Parent
{
    public override void Display()
    {
        Console.WriteLine("Child Display");
    }
}

internal class Program
{
    static void Main()
    {
        // Polymorphism
        Parent p = new Child();

        // Calls the overridden method from Child
        p.Display();
    }
}
