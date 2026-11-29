using BooksClient.Models;
using BooksClient.Services;

namespace BooksClient.Screens;

// Book list with search, selection and "New".
public class HomeScreen : Screen
{
    private string _searchText = "";

    public HomeScreen(BooksApiClient api) : base(api)
    {
    }

    public override async Task RunAsync()
    {
        while (true)
        {
            // Reloaded on every loop, so changes from Details are shown.
            List<Book> books = _searchText == ""
                ? await Api.GetAllAsync()
                : await Api.SearchAsync(_searchText);

            PrintTitle("HOME");
            if (_searchText != "")
                Console.WriteLine($"Search: \"{_searchText}\"");

            if (books.Count == 0)
                Console.WriteLine("No books found.");

            foreach (var book in books)
                Console.WriteLine(book);

            Console.WriteLine();
            Console.WriteLine("[id] open book   [S] search   [C] clear search   [N] new book   [Q] quit");
            var input = Ask("> ").ToUpper();

            if (input == "Q")
                return;

            if (input == "S")
                _searchText = Ask("Search by title or author: ");
            else if (input == "C")
                _searchText = "";
            else if (input == "N")
                await new DetailsScreen(Api, null).RunAsync();
            else if (int.TryParse(input, out int id))
                await OpenBookAsync(id);
            else
                Console.WriteLine("Unknown command.");
        }
    }

    private async Task OpenBookAsync(int id)
    {
        var book = await Api.GetByIdAsync(id);
        if (book == null)
        {
            Console.WriteLine($"Book {id} not found.");
            return;
        }

        await new DetailsScreen(Api, book).RunAsync();
    }
}
