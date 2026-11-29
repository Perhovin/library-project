namespace BooksApi.Models;

// Inherits Id from BaseEntity.
public class Book : BaseEntity
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public string Isbn { get; set; } = "";

    public override string ToString()
    {
        return $"{Id}. {Title} - {Author} ({Year})";
    }
}
