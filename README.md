# Library

A simple book library: an ASP.NET Core Web API backend and a console client.

## Projects

- **BooksApi** – Web API (.NET 10, EF Core, SQLite). Stores books: title, author, year, ISBN.
- **BooksClient** – console app with Home and Details screens; talks to the API over HTTP.

## How it works

```
BooksClient (console)                         BooksApi (server)
Home / Details ─► BooksApiClient ── HTTP/JSON ──► BooksController ─► BookRepository ─► LibraryDbContext ─► SQLite
```

1. The user picks an action on the **Home** or **Details** screen.
2. **BooksApiClient** sends an HTTP request (GET, POST, PUT, DELETE) to the API.
3. **BooksController** receives the request and calls the repository.
4. **BookRepository** performs the operation (implements `IBookRepository`).
5. **LibraryDbContext** (EF Core) translates it into SQL for the SQLite database.
6. The result goes back as JSON; the client shows it and returns to Home with a refreshed list.

## Structure

```
BooksApi/
  Models/        BaseEntity (abstract, Id), Book
  Data/          LibraryDbContext – database connection, sample data
  Repositories/  IBookRepository (interface), BookRepository
  Controllers/   BooksController – API endpoints
  Program.cs     service registration, database creation
  books.sql      table script

BooksClient/
  Models/        Book
  Services/      BooksApiClient – HTTP requests to the API
  Screens/       Screen (abstract), HomeScreen, DetailsScreen
  Program.cs     starts the Home screen
```

## OOP

- **Inheritance:** `Book : BaseEntity`, `HomeScreen : Screen`, `DetailsScreen : Screen`
- **Abstract classes:** `BaseEntity`, `Screen`
- **Interface:** `IBookRepository` implemented by `BookRepository`
- **Polymorphism:** `override` of `ToString()` and `RunAsync()`

## API

| Method | Route | Action |
|---|---|---|
| GET | `/api/books` | Get all |
| GET | `/api/books/{id}` | Get by id |
| GET | `/api/books/search?text=...` | Search by title or author |
| POST | `/api/books` | Add |
| PUT | `/api/books/{id}` | Update |
| DELETE | `/api/books/{id}` | Delete |

## Database

The SQLite database (`books.db`) is created automatically on first run with sample data.
The table script is in [`BooksApi/books.sql`](BooksApi/books.sql).

## Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# Terminal 1 – API (http://localhost:5141)
dotnet run --project BooksApi

# Terminal 2 – client
dotnet run --project BooksClient
```

## Client usage

- **Home:** `[id]` open book, `S` search, `C` clear search, `N` new book, `Q` quit
- **Details:** `E` edit, `D` delete, `N` save new book (only when opened via New), `B` back
