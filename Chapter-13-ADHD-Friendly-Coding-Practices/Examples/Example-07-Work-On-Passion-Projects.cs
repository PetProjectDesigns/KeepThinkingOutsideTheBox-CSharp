// Chapter 13 - Example 07
// Section: Work On Passion Projects
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter13.Example07;

class Song
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public int Duration { get; set; } // in seconds
}

internal class Program
{
    static void Main()
    {
        var song = new Song { Title = "Example Song", Artist = "Example Artist", Duration = 215 };
        Console.WriteLine($"{song.Title} by {song.Artist} ({song.Duration} seconds)");
    }
}
