using BookStore.Services;
using BookStore.Data;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<BookStoreContext>()
    .UseInMemoryDatabase("BookStoreDb")
    .Options;

using var context = new BookStoreContext(options);
var bookService = new BookService(context);
var authorService = new AuthorService(context);

bool exit = false;

while (!exit)
{
    Console.WriteLine("\nBOOK STORE MENU");
    Console.WriteLine("1. Add new book");
    Console.WriteLine("2. Show all books");
    Console.WriteLine("3. Remove book");
    Console.WriteLine("4. Order a book");
    Console.WriteLine("5. Add new author");
    Console.WriteLine("6. Show all authors");
    Console.WriteLine("7. Exit");
    Console.Write("Choose an option: ");

    var input = Console.ReadLine();
    switch (input)
    {
        case "1":
            Console.Write("Enter book title: ");
            var title = Console.ReadLine() ?? "";
            Console.Write("Enter book genre: ");
            var genre = Console.ReadLine() ?? "";
            Console.Write("Enter book price: ");
            var price = decimal.Parse(Console.ReadLine() ?? "0");
            bookService.AddBook(title, price, genre);
            Console.WriteLine("Book added!");
            break;

        case "2":
            var books = bookService.GetAllBooks();
            Console.WriteLine("\nBooks:");
            foreach (var book in books)
            {
                Console.WriteLine($"Id: {book.Id}, Title: {book.Title}, Genre: {book.Genre}, Price: {book.Price}");
            }
            break;

        case "3":
            Console.Write("Enter book Id to remove: ");
            var idToRemove = int.Parse(Console.ReadLine() ?? "0");
            bookService.DeleteBook(idToRemove);
            Console.WriteLine("Book removed!");
            break;

        case "4":
            Console.Write("Enter book Id to order: ");
            var idToOrder = int.Parse(Console.ReadLine() ?? "0");
            bookService.OrderBook(idToOrder);
            break;

        case "5":
            Console.Write("Enter author name: ");
            var name = Console.ReadLine() ?? "";
            authorService.AddAuthor(name);
            Console.WriteLine("Author added!");
            break;

        case "6":
            var authors = authorService.GetAllAuthors();
            Console.WriteLine("\nAuthors:");
            foreach (var author in authors)
            {
                Console.WriteLine($"Id: {author.Id}, Name: {author.Name}");
            }
            break;

        case "7":
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid option. Try again.");
            break;
    }
}