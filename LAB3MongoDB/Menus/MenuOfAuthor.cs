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
    public class MenuOfAuthor
    {
        public static async Task AuthorsMenu(AuthorService authorService)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("Author Menu:");             
                Console.WriteLine("1. Create Author");
                Console.WriteLine("2. Read All Authors");
                Console.WriteLine("3. Read  Author By ID");
                Console.WriteLine("4. Update Author");
                Console.WriteLine("5. Delete Author");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await CreateAuthor(authorService);
                        break;

                    case "2":
                        await ReadAuthors(authorService);
                        break;
                    case "3":
                        await ReadAuthorByID(authorService);
                        break;
                    case "4":
                        await UpdateAuthor(authorService);
                        break;
                    case "5":
                        await DeleteAuthor(authorService);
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
        // Create Author
        private static async Task CreateAuthor(AuthorService authorService)
        {
            Console.WriteLine("AuthorId (only full number)");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out var authorId))
            {
                Console.WriteLine("Invalid number");
                return;

            }
            var existing = await authorService.GetAuthorByIdAsync(authorId);
            if (existing != null)
            {
                Console.WriteLine("Author with this ID already exists.");
                return;
            }
            Console.WriteLine("First Name:");
            var firstName = Console.ReadLine()?.Trim();
            Console.WriteLine("Last Name:");
            var lastName = Console.ReadLine()?.Trim();
            Console.WriteLine("Nationality:");
            var nationality = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                Console.WriteLine("First Name and Last Name cannot be empty.");
                return;
            }
            var newAuthor = new Author
            {
                AuthorId = authorId,
                FirstName = firstName,
                LastName = lastName,
                Nationality = nationality
            };
            await authorService.CreateAuthorAsync(newAuthor);
            Console.WriteLine("Author created successfully.");
            Console.ReadLine();
        }

        // Read All Authors
        private static async Task ReadAuthors(AuthorService authorService)
        {
            var authors = await authorService.GetAllAuthorsAsync();
            Console.WriteLine("Authors:");
            if (authors.Count == 0)
            {
                Console.WriteLine("No authors found.");
                return;
            }
            foreach (var author in authors)
            {
                Console.WriteLine($"ID: {author.AuthorId}, First Name: {author.FirstName}, Nationality: {author.Nationality}");
            }

        }
        // Read Author by ID
        private static async Task ReadAuthorByID(AuthorService authorService)
        {
            Console.WriteLine("Enter Author ID to view:");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var authorId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var author = await authorService.GetAuthorByIdAsync(authorId);
            if (author == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }
            Console.WriteLine($"ID: {author.AuthorId}, First Name: {author.FirstName}, Last Name: {author.LastName}, Nationality: {author.Nationality}");
        }

        // Update Author 

        private static async Task UpdateAuthor(AuthorService authorService) 
        {
            Console.WriteLine("Enter Author ID to update:");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var authorId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var existingAuthor = await authorService.GetAuthorByIdAsync(authorId);
            if (existingAuthor == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }
            Console.WriteLine("New First Name:");
            var firstName = Console.ReadLine()?.Trim();
            Console.WriteLine("New Last Name:");
            var lastName = Console.ReadLine()?.Trim();
            Console.WriteLine("Nationality"); 
            var nationality = Console.ReadLine()?.Trim();

            var newfirstName = string.IsNullOrWhiteSpace(firstName) ? existingAuthor.FirstName : firstName;
            var newlastName = string.IsNullOrWhiteSpace(lastName) ? existingAuthor.LastName : lastName;
            var newnationality = string.IsNullOrWhiteSpace(nationality) ? existingAuthor.Nationality : nationality;

            var ok = await authorService.UpdateAuthorAsync(authorId, newfirstName, newlastName, newnationality);
            Console.WriteLine(ok ? "Author updated successfully." : "Failed to update author.");
        }
        // Delete Author
        private static async Task DeleteAuthor(AuthorService authorService)
        {
            Console.WriteLine("Enter Author ID to delete:");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var authorId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var existingAuthor = await authorService.GetAuthorByIdAsync(authorId);
            if (existingAuthor == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }
            var ok = await authorService.DeleteAuthorAsync(authorId);
            Console.WriteLine(ok ? "Author deleted successfully." : "Failed to delete author.");
            Console.ReadKey();

        } 
    }
}
                               