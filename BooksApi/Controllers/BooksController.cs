using BooksApi.Models;
using BooksApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;

    public BooksController(IBookRepository repository)
    {
        _repository = repository;
    }

    // GET api/books
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repository.GetAll());
    }

    // GET api/books/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var book = _repository.GetById(id);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    // GET api/books/search?text=tolstoy
    [HttpGet("search")]
    public IActionResult Search(string text)
    {
        return Ok(_repository.Search(text));
    }

    // POST api/books
    [HttpPost]
    public IActionResult Add(Book book)
    {
        var created = _repository.Add(book);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/books/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Book book)
    {
        if (!_repository.Update(id, book))
            return NotFound();

        return NoContent();
    }

    // DELETE api/books/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_repository.Delete(id))
            return NotFound();

        return NoContent();
    }
}
