// Chapter 11 - Example 06
// Section: Working with async and await in Real-World Scenarios

using System.Net.Http;
using System.Threading.Tasks;
using System;

namespace Chapter11.Example06;

class Program
{
    static async Task Main()
    {
        string url = "https://jsonplaceholder.typicode.com/posts/1";

        using (HttpClient client = new HttpClient())
        {
            string response = await client.GetStringAsync(url);
            Console.WriteLine(response); // Display fetched data
        }
    }
}
