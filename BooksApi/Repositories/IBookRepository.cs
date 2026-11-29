using BooksApi.Models;

namespace BooksApi.Repositories;

// Defines what can be done with books; implemented by BookRepository.
public interface IBookRepository
{
    List<Book> GetAll();
    Book? GetById(int id);
    Book Add(Book book);
    bool Update(int id, Book book);
    bool Delete(int id);
    List<Book> Search(string text);
}
