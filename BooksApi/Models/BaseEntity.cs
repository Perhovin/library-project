namespace BooksApi.Models;

// Common base for all database entities; cannot be instantiated directly.
public abstract class BaseEntity
{
    public int Id { get; set; }
}
