using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LAB3MongoDB.Models;
using LAB3MongoDB.Services;
using LAB3MongoDB.Data;
using MongoDB.Driver;

namespace LAB3MongoDB.Menus
{
    public class MenuOfBooks
    {
        public static async Task BooksMenu(BookService bookService)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("Book Menu:");
                Console.WriteLine("1. Create Book");
                Console.WriteLine("2. View All Books");
                Console.WriteLine("3. View All Books By ISBN13");
                Console.WriteLine("4. Update Book");
                Console.WriteLine("5. Delete Book");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await CreateBook(bookService);
                        break;
                    case "2":
                        await ReadAllBooks(bookService);
                        break;
                    case "3":
                        await ReadBooksByISBN13(bookService);
                        break;
                    case "4":
                        await UpdateBook(bookService);
                        break;
                    case "5":
                        await DeleteBook(bookService);
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        // Create Book
        private static async Task CreateBook(BookService bookService)
        {
            Console.WriteLine("ISBN13:");
            string isbn13 = Console.ReadLine();
            Console.WriteLine("Title:");
            string title = Console.ReadLine();
            Console.WriteLine("Language:");
            string language = Console.ReadLine();
            Console.WriteLine("Price (decimal):");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Publish Date (yyyy-MM-dd):");
            DateTime publishDate = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("AuthorId (only full number):");
            int authorId = int.Parse(Console.ReadLine());
            Console.WriteLine("PublisherId (only full number):");
            int publisherId = int.Parse(Console.ReadLine());
            Book newBook = new Book
            {
                Isbn13 = isbn13,
                Title = title,
                Language = language,
                Price = price,
                PublishDate = publishDate,
                AuthorId = authorId,
                PublisherId = publisherId
            };
            await bookService.AddBookAsync(newBook);
            Console.WriteLine("Book created successfully.");

        }
        // Read All Books
        private static async Task ReadAllBooks(BookService bookService)
        {
            var books = await bookService.GetAllBooksAsync();
            foreach (var book in books)
            {
                Console.WriteLine($"ISBN13: {book.Isbn13}, Title: {book.Title}, Language: {book.Language}, Price: {book.Price}, Publish Date: {book.PublishDate.ToShortDateString()}, AuthorId: {book.AuthorId}, PublisherId: {book.PublisherId}");
            }
        }
        // Read Books by ISBN13
        private static async Task ReadBooksByISBN13(BookService bookService)
        {
            Console.WriteLine("Enter ISBN13:");
            string isbn13 = Console.ReadLine();
            var book = await bookService.GetBookByIsbn13Async(isbn13);
            if (book != null)
            {
                Console.WriteLine($"ISBN13: {book.Isbn13}, Title: {book.Title}, Language: {book.Language}, Price: {book.Price}, Publish Date: {book.PublishDate.ToShortDateString()}, AuthorId: {book.AuthorId}, PublisherId: {book.PublisherId}");
            }
            else
            {
                Console.WriteLine("Book not found check your ISBN13 numbers.");
            }
        }
        // Update Book
        private static async Task UpdateBook(BookService bookService)
        {
            Console.WriteLine("Enter ISBN13 of the book to update:");
            string isbn13 = Console.ReadLine();
            Console.WriteLine("New Title:");
            string title = Console.ReadLine();
            Console.WriteLine("New Language:");
            string language = Console.ReadLine();
            Console.WriteLine("New Price (decimal):");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.WriteLine("New Publish Date (yyyy-MM-dd):");
            DateTime publishDate = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("New AuthorId (only full number):");
            int authorId = int.Parse(Console.ReadLine());
            Console.WriteLine("New PublisherId (only full number):");
            int publisherId = int.Parse(Console.ReadLine());
            bool updated = await bookService.UpdateBookAsync(isbn13, title, language, price, publishDate, authorId, publisherId);
            if (updated)
            {
                Console.WriteLine("Book updated successfully.");
            }
            else
            {
                Console.WriteLine("Book not found or update failed.");
            }
        }
        // Delete Book
        private static async Task DeleteBook(BookService bookService)
        {
            Console.WriteLine("Enter ISBN13 of the book to delete:");
            string isbn13 = Console.ReadLine();
            bool deleted = await bookService.DeleteBookAsync(isbn13);
            if (deleted)
            {
                Console.WriteLine("Book deleted successfully.");
            }
            else
            {
                Console.WriteLine("Book not found or deletion failed.");
            }
        }   

    }
}