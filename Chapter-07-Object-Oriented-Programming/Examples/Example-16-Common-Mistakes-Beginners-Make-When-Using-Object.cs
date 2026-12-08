// Chapter 07 - Example 16
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example16;

class Parent
{
    public void Display()
    {
        Console.WriteLine("Parent Display");
    }
}


class Child : Parent
{
    public void Display()
    {
        // Method hiding, not overriding
        Console.WriteLine("Child Display");
    }
}

internal class Program
{
    static void Main()
    {
        Child child = new Child();
        child.Display();

        Parent parent = new Child();
        parent.Display();   // the hidden method is not used here
    }
}
