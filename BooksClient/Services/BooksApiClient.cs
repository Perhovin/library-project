using System.Net.Http.Json;
using BooksClient.Models;

namespace BooksClient.Services;

// Sends HTTP requests to BooksApi.
public class BooksApiClient
{
    private readonly HttpClient _http;

    public BooksApiClient(string baseAddress)
    {
        _http = new HttpClient { BaseAddress = new Uri(baseAddress) };
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<Book>>("api/books") ?? new List<Book>();
    }

    // Returns null if the book is not found (404).
    public async Task<Book?> GetByIdAsync(int id)
    {
        var response = await _http.GetAsync($"api/books/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Book>();
    }

    public async Task<List<Book>> SearchAsync(string text)
    {
        var url = $"api/books/search?text={Uri.EscapeDataString(text)}";
        return await _http.GetFromJsonAsync<List<Book>>(url) ?? new List<Book>();
    }

    public async Task<bool> AddAsync(Book book)
    {
        var response = await _http.PostAsJsonAsync("api/books", book);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var response = await _http.PutAsJsonAsync($"api/books/{book.Id}", book);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/books/{id}");
        return response.IsSuccessStatusCode;
    }
}
