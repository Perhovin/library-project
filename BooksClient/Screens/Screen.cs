using BooksClient.Services;

namespace BooksClient.Screens;

// Base class for all screens.
public abstract class Screen
{
    protected readonly BooksApiClient Api;

    protected Screen(BooksApiClient api)
    {
        Api = api;
    }

    // Each screen implements its own logic.
    public abstract Task RunAsync();

    protected static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {title} =====");
    }

    protected static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }
}
