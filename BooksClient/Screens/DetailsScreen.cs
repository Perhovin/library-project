using BooksClient.Models;
using BooksClient.Services;

namespace BooksClient.Screens;

// Shows one book. Existing book: Edit / Delete. Opened via "New": New only.
public class DetailsScreen : Screen
{
    private readonly Book? _book;

    // book == null means the user came from "New".
    public DetailsScreen(BooksApiClient api, Book? book) : base(api)
    {
        _book = book;
    }

    private bool IsNew => _book == null;

    // Every action returns to Home, which then reloads the list.
    public override async Task RunAsync()
    {
        while (true)
        {
            PrintTitle(IsNew ? "DETAILS (new book)" : "DETAILS");
            if (_book != null)
                PrintBook(_book);

            Console.WriteLine();
            Console.WriteLine(IsNew
                ? "[N] new (enter data and save)   [B] back"
                : "[E] edit   [D] delete   [B] back");

            var input = Ask("> ").ToUpper();

            if (input == "B")
                return;

            if (IsNew && input == "N")
            {
                await CreateAsync();
                return;
            }

            if (!IsNew && input == "E")
            {
                await EditAsync(_book!);
                return;
            }

            if (!IsNew && input == "D")
            {
                await DeleteAsync(_book!);
                return;
            }

            Console.WriteLine("Unknown command.");
        }
    }

    private async Task CreateAsync()
    {
        var book = ReadBook(new Book());
        var ok = await Api.AddAsync(book);
        Console.WriteLine(ok ? "Book added." : "Error: book was not added.");
    }

    private async Task EditAsync(Book book)
    {
        Console.WriteLine("Press Enter to keep the current value.");
        var updated = ReadBook(book);
        var ok = await Api.UpdateAsync(updated);
        Console.WriteLine(ok ? "Book updated." : "Error: book was not updated.");
    }

    private async Task DeleteAsync(Book book)
    {
        if (Ask($"Delete \"{book.Title}\"? (y/n): ").ToLower() != "y")
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        var ok = await Api.DeleteAsync(book.Id);
        Console.WriteLine(ok ? "Book deleted." : "Error: book was not deleted.");
    }

    // Asks for each field; empty input keeps the current value.
    private static Book ReadBook(Book current)
    {
        var title = Ask($"Title [{current.Title}]: ");
        var author = Ask($"Author [{current.Author}]: ");
        var year = AskYear(current.Year);
        var isbn = Ask($"ISBN [{current.Isbn}]: ");

        return new Book
        {
            Id = current.Id,
            Title = title == "" ? current.Title : title,
            Author = author == "" ? current.Author : author,
            Year = year,
            Isbn = isbn == "" ? current.Isbn : isbn
        };
    }

    // Repeats until a valid number (or Enter) is given.
    private static int AskYear(int current)
    {
        while (true)
        {
            var input = Ask($"Year [{current}]: ");
            if (input == "")
                return current;
            if (int.TryParse(input, out int year))
                return year;

            Console.WriteLine("Year must be a number.");
        }
    }

    private static void PrintBook(Book book)
    {
        Console.WriteLine($"Id:     {book.Id}");
        Console.WriteLine($"Title:  {book.Title}");
        Console.WriteLine($"Author: {book.Author}");
        Console.WriteLine($"Year:   {book.Year}");
        Console.WriteLine($"ISBN:   {book.Isbn}");
    }
}
