// Chapter 07 - Example 17
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example17;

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
        Parent p = new Parent();
        Child c = new Child();

        // Always calls Parent method, even for Child objects
        p.Display();
    }
}
