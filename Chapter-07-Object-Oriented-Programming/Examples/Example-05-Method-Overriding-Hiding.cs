// Chapter 07 - Example 05
// Section: Method Overriding & Hiding

namespace Chapter07.Example05;

class Parent
{
    public virtual void Greet()
    {
        Console.WriteLine("Hello from the parent!");
    }
}


class Child : Parent
{
    public override void Greet()
    {
        Console.WriteLine("Hello from the child!");
    }
}

internal class Program
{
    static void Main()
    {
        Parent obj = new Child();

        obj.Greet(); // Outputs: Hello from the child!
    }
}
