// Chapter 07 - Example 13
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example13;

class Animal { }

class Mammal : Animal { }

class Dog : Mammal { }

class Puppy : Dog { } // Unnecessary extra layer

internal class Program
{
    static void Main()
    {
        Puppy puppy = new Puppy();
        Console.WriteLine("A Puppy is also an Animal: " + (puppy is Animal));
    }
}
