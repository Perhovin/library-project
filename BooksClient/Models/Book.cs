namespace BooksClient.Models;

// Client-side copy of the server's Book; JSON from the API is converted into it.
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public string Isbn { get; set; } = "";

    public override string ToString()
    {
        return $"{Id}. {Title} - {Author} ({Year})";
    }
}
