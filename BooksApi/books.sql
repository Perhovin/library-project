-- Books table (SQLite).
-- The app creates it automatically via EnsureCreated; this script is for manual setup.

CREATE TABLE IF NOT EXISTS Books (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    Title   TEXT    NOT NULL,
    Author  TEXT    NOT NULL,
    Year    INTEGER NOT NULL,
    Isbn    TEXT    NOT NULL
);

INSERT INTO Books (Title, Author, Year, Isbn) VALUES
    ('The Master and Margarita', 'Mikhail Bulgakov',  1967, '978-5-17-090624-3'),
    ('Crime and Punishment',     'Fyodor Dostoevsky', 1866, '978-5-04-099622-4'),
    ('War and Peace',            'Leo Tolstoy',       1869, '978-5-389-06256-6');
