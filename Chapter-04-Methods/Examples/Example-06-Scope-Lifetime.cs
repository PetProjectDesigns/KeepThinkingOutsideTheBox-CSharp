// Chapter 04 - Example 06
// Section: Scope & Lifetime

using System;

namespace Chapter04.Example06;

class Example {
    // Accessible from any instance of the class
    public int instanceVar = 10;

    // Only accessible within this class
    private int privateVar = 5;

    // Shared across all instances, and usable without creating an object
    static int staticVar = 20;

    public void ShowInstanceVar() {
        // Both of these are accessible from inside the class
        Console.WriteLine("Instance Variable: " + instanceVar);
        Console.WriteLine("Private Variable: " + privateVar);
    }

    static void ShowStaticVar() {
        // A static method can reach a static field with no object at all
        Console.WriteLine("Static Variable: " + staticVar);
    }

    public void LocalScopeExample() {
        // A local variable: it exists ONLY inside this method
        int localVar = 50;
        Console.WriteLine("Local Variable: " + localVar);
    }

    static void Main() {
        // Create an instance so the instance members can be reached
        Example obj = new Example();

        // Works, because instanceVar and privateVar are both in scope here
        obj.ShowInstanceVar();

        // Works, though localVar only exists while the method is running
        obj.LocalScopeExample();

        // Called directly, with no object, because it is static
        ShowStaticVar();

        // Trying to reach localVar out here would not compile:
        // Console.WriteLine(localVar);
    }
}
