using BooksApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksApi.Data;

// Maps C# objects to database tables.
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    // Books table.
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Initial data added when the database is created.
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Master and Margarita", Author = "Mikhail Bulgakov", Year = 1967, Isbn = "978-5-17-090624-3" },
            new Book { Id = 2, Title = "Crime and Punishment", Author = "Fyodor Dostoevsky", Year = 1866, Isbn = "978-5-04-099622-4" },
            new Book { Id = 3, Title = "War and Peace", Author = "Leo Tolstoy", Year = 1869, Isbn = "978-5-389-06256-6" }
        );
    }
}
