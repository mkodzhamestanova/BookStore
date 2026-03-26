using BookStore.Data;
using BookStore.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookStore.Services
{
    public class BookService
    {
        private readonly BookStoreContext _context;

        public BookService(BookStoreContext context)
        {
            _context = context;
        }

        public void AddBook(string title, decimal price, string genre)
        {
            var book = new Book { Title = title, Price = price, Genre = genre };
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void OrderBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                Console.WriteLine($"You ordered: {book.Title} ({book.Genre}) - {book.Price:C}");
            }
            else
            {
                Console.WriteLine("Book not found!");
            }
        }

        public List<Book> GetAllBooks()
        {
            return _context.Books.ToList();
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
    }
}