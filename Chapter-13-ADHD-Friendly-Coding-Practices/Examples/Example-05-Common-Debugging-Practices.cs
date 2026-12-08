// Chapter 13 - Example 05
// Section: Common Debugging Practices

using System;

namespace Chapter13.Example05;

class Player
{
    static int health = 100;

    static void Main()
    {
        Console.WriteLine("Health before damage: " + health);
        TakeDamage(10);
        Console.WriteLine("Health after damage: " + health);
    }

    static void TakeDamage(int damage)
    {
        health -= damage;
    }
}
