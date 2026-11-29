using BooksClient.Screens;
using BooksClient.Services;

var api = new BooksApiClient("http://localhost:5141/");

try
{
    await new HomeScreen(api).RunAsync();
}
catch (HttpRequestException)
{
    Console.WriteLine("Cannot connect to the server. Start BooksApi first.");
}
