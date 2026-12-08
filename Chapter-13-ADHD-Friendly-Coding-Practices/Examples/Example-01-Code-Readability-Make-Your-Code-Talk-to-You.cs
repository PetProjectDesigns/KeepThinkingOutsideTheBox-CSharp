// Chapter 13 - Example 01
// Section: Code Readability: Make Your Code Talk to You

namespace Chapter13.Example01;

internal class Program
{
    // This method calculates the player's score based on current level and items collected
    public static int CalculateScore(int level, int itemsCollected)
    {
        return (level * 100) + (itemsCollected * 25);
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
