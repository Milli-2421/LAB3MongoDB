using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using LAB3MongoDB.Configuration;
using LAB3MongoDB.Data;
using LAB3MongoDB.Models;
using LAB3MongoDB.Services;
using LAB3MongoDB.Menus;


namespace LAB3MongoDB
{
    internal class Program
    {
        static async Task Main(string[] args)
        { 
            
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionstring = configuration["MongoDb:ConnectionString"];
            var databasename = configuration["MongoDb:DatabaseName"];
        
            var mongoSettings = configuration.GetSection("MongoDBSettings").Get<MongoDbSetting>();
  
            var context = new MongoDbContext(connectionstring, databasename);
    
            var authorService = new AuthorService(context);
            var bookService = new BookService(context);
            var publisherService = new PuplisherService(context);
            bool running = true;
            while (running)
            {
                Console.WriteLine("Main Menu:");
                Console.WriteLine("1. Author Menu");
                Console.WriteLine("2. Book Menu");
                Console.WriteLine("3. Publisher Menu");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await MenuOfAuthor.AuthorsMenu(authorService);
                        break;
                    case "2":
                        await MenuOfBooks.BooksMenu(bookService);
                        break;
                    case "3":
                        await MenuOfPublisher.PublisherMenu(publisherService);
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
    }
}
