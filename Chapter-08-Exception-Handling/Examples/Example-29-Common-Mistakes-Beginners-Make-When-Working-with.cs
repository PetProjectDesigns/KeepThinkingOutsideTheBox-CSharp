// Chapter 08 - Example 29
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with ConfigurationException.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example29;

class ConfigurationException : Exception
{
    public ConfigurationException(string message) : base(message) { }
}

internal class Program
{
    static void Main()
    {

        throw new ConfigurationException("Invalid configuration: Missing API key.");
    }
}
