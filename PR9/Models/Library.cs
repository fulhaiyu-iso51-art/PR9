namespace PR9.Models;

using System;
using System.Collections.Generic;
using System.Linq;

public class Library
{
    public List<Book> Books { get; set; } = new();

    public void AddBook(Book b)
    {
        if (string.IsNullOrWhiteSpace(b.Title))
            throw new Exception("Назва книги порожня");

        if (Books.Any(x => x.Title == b.Title))
            throw new Exception("Книга вже існує");

        Books.Add(b);
    }
}