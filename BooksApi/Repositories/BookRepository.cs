using BooksApi.Data;
using BooksApi.Models;

namespace BooksApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    // DbContext is provided automatically (registered in Program.cs).
    public BookRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public List<Book> GetAll()
    {
        return _db.Books.ToList();
    }

    public Book? GetById(int id)
    {
        return _db.Books.Find(id);
    }

    public Book Add(Book book)
    {
        book.Id = 0; // let the database assign the Id
        _db.Books.Add(book);
        _db.SaveChanges();
        return book;
    }

    // Returns false if the book does not exist.
    public bool Update(int id, Book book)
    {
        var existing = _db.Books.Find(id);
        if (existing == null)
            return false;

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Year = book.Year;
        existing.Isbn = book.Isbn;
        _db.SaveChanges();
        return true;
    }

    // Returns false if the book does not exist.
    public bool Delete(int id)
    {
        var existing = _db.Books.Find(id);
        if (existing == null)
            return false;

        _db.Books.Remove(existing);
        _db.SaveChanges();
        return true;
    }

    // Finds books whose title or author contains the text (case-insensitive).
    public List<Book> Search(string text)
    {
        text = text.ToLower();
        return _db.Books
            .Where(b => b.Title.ToLower().Contains(text) || b.Author.ToLower().Contains(text))
            .ToList();
    }
}
