// Chapter 04 - Example 20
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example20;

internal class Program
{
    static void Task1() { Console.WriteLine("Task 1"); }

    static void Task2() { Console.WriteLine("Task 2"); }

    static void Task3() { Console.WriteLine("Task 3"); }

    static void ProcessData()
    {
        Task1();
        Task2();
        Task3();
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
