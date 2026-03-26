using Xunit;
using BookStore.Data;
using BookStore.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BookStore.Tests
{
    public class BookServiceTests2
    {
        private static BookService GetServiceWithInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<BookStoreContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new BookStoreContext(options);
            return new BookService(context);
        }

        [Fact]
        public void AddBook_ShouldAddBook()
        {
            var service = GetServiceWithInMemoryDb();
            service.AddBook("Test Book", 10, "Fiction");

            var books = service.GetAllBooks();
            Assert.Single(books);
            Assert.Equal("Test Book", books[0].Title);
            Assert.Equal("Fiction", books[0].Genre);
            Assert.Equal(10, books[0].Price);
        }

        [Fact]
        public void DeleteBook_ShouldRemoveBook()
        {
            var service = GetServiceWithInMemoryDb();

            service.AddBook("Book to Delete", 20, "Science");
            var book = service.GetAllBooks()[0];

            service.DeleteBook(book.Id);

            var books = service.GetAllBooks();
            Assert.Empty(books);
        }

        [Fact]
        public void OrderBook_ShouldWork()
        {
            var service = GetServiceWithInMemoryDb();

            service.AddBook("Order Book", 15, "Fantasy");
            var book = service.GetAllBooks()[0];

            service.OrderBook(book.Id);
        }
    }
}

namespace BookStore.Tests
{
    public class AuthorServiceTests
    {
        private static AuthorService GetServiceWithInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<BookStoreContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new BookStoreContext(options);
            return new AuthorService(context);
        }

        [Fact]
        public void AddAuthor_ShouldAddAuthor()
        {
            var service = GetServiceWithInMemoryDb();
            service.AddAuthor("Test Author");

            var authors = service.GetAllAuthors();
            Assert.Single(authors);
            Assert.Equal("Test Author", authors[0].Name);
        }

        [Fact]
        public void GetAllAuthors_ShouldReturnAllAuthors()
        {
            var service = GetServiceWithInMemoryDb();
            service.AddAuthor("Author 1");
            service.AddAuthor("Author 2");

            var authors = service.GetAllAuthors();
            Assert.Equal(2, authors.Count);
        }

        [Fact]
        public void DeleteAuthor_ShouldRemoveAuthor()
        {
            var service = GetServiceWithInMemoryDb();
            service.AddAuthor("Author to Delete");
            var author = service.GetAllAuthors()[0];

            service.DeleteAuthor(author.Id);

            var authors = service.GetAllAuthors();
            Assert.Empty(authors);
        }
    }
}