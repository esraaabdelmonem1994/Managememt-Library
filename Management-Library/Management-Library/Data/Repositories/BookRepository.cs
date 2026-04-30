using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "books.json");

        public List<Book> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Book>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }

        public void Save(List<Book> books)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(books));
        }
        public Book? GetById(int id)
        {
            return GetAll().FirstOrDefault(book => book.ID == id);
        }

        public void Add(Book book)
        {
            var books = GetAll();
            book.ID = books.Any() ? books.Max(b => b.ID) + 1 : 1;
            books.Add(book);
            Save(books);
        }

        public void Update(Book book)
        {
            var books = GetAll();
            var index = books.FindIndex(book => book.ID == book.ID);
            books[index] = book;
            Save(books);
        }

        public void Delete(int id)
        {
            var books = GetAll();
            books.RemoveAll(book => book.ID == id);
            Save(books);
        }

        public List<Book> Search(string text)
        {
            var books = GetAll();
            List<Book> filteredBooks = new List<Book>();
            foreach (Book book in books)
            {
                string bookData = book.Title.ToLower() + " " + book.Author.ToLower() + " " + book.Category + " " + book.ISBN.ToLower();
                if (bookData.Contains(text.ToLower()))
                {
                    filteredBooks.Add(book);
                }
            }
            return filteredBooks;
        }

        public List<Book>? GetBooksByIds(List<int> ids)
        {
            return GetAll().Where(row => ids.Contains(row.ID)).ToList();
        }

        public List<Book> GetAvailableBooks()
        {
            return GetAll().Where(row => row.IsAvailable).ToList();
        }
    }
}
