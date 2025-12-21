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
    public class MenuOfPublisher
    {
        public static async Task PublisherMenu(PuplisherService publisherService)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("Publisher Menu:");
                Console.WriteLine("1. Create Publisher");
                Console.WriteLine("2. View All Publishers");
                Console.WriteLine("3. View  Publishers by ID");
                Console.WriteLine("4. Update Publisher");
                Console.WriteLine("5. Delete Publisher");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await CreatePublisher(publisherService);
                        break;
                    case "2":
                        await ReadAllPublishers(publisherService);
                        break;
                    case "3":
                        await ReadPublisherByID(publisherService);
                        break;
                    case "4":
                        await UpdatePublisher(publisherService);
                        break;
                    case "5":
                        await DeletePublisher(publisherService);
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

        // Create Publisher
        private static async Task CreatePublisher(PuplisherService publisherService)
        {
            Console.WriteLine("PublisherId (only full number):");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var publisherId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var existing = await publisherService.GetPublisherByIdAsync(publisherId);
            if (existing != null)
            {
                Console.WriteLine("Publisher with this ID already exists.");
                return;
            }
            Console.WriteLine("Publisher Name:");
            string publisherName = Console.ReadLine();
            Console.WriteLine("Country:");
            string country = Console.ReadLine();
            var publisher = new Publisher
            {
                PublisherId = publisherId,
                PublisherName = publisherName,
                Country = country
            };
            await publisherService.AddPublisherAsync(publisher);
            Console.WriteLine("Publisher created successfully.");
        }

        // Read All Publishers
        private static async Task ReadAllPublishers(PuplisherService publisherService)
        {
            var publishers = await publisherService.GetAllPublishersAsync();
            Console.WriteLine("Publishers:");
            foreach (var publisher in publishers)
            {
                Console.WriteLine($"ID: {publisher.PublisherId}, Name: {publisher.PublisherName}, Country: {publisher.Country}");
            }
        }
        // Read Publisher by ID
        private static async Task ReadPublisherByID(PuplisherService publisherService)
        {
            Console.WriteLine("Enter Publisher ID (only full number):");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var publisherId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var publisher = await publisherService.GetPublisherByIdAsync(publisherId);
            if (publisher != null)
            {
                Console.WriteLine($"ID: {publisher.PublisherId}, Name: {publisher.PublisherName}, Country: {publisher.Country}");
            }
            else
            {
                Console.WriteLine("Publisher not found.");
            }
        }
        // Update Publisher
        private static async Task UpdatePublisher(PuplisherService publisherService)
        {
            Console.WriteLine("Enter Publisher ID to update (only full number):");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var publisherId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            var existing = await publisherService.GetPublisherByIdAsync(publisherId);
            if (existing == null)
            {
                Console.WriteLine("Publisher not found.");
                return;
            }
            Console.WriteLine("New Publisher Name:");
            string publisherName = Console.ReadLine();
            Console.WriteLine("New Country:");
            string country = Console.ReadLine();
            bool updated = await publisherService.UpdatePublisherAsync(publisherId, publisherName, country);
            if (updated)
            {
                Console.WriteLine("Publisher updated successfully.");
            }
            else
            {
                Console.WriteLine("Failed to update publisher.");
            }
        }
        // Delete Publisher
        private static async Task DeletePublisher(PuplisherService publisherService)
        {
            Console.WriteLine("Enter Publisher ID to delete (only full number):");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var publisherId))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            bool deleted = await publisherService.DeletePublisherAsync(publisherId);
            if (deleted)
            {
                Console.WriteLine("Publisher deleted successfully.");
            }
            else
            {
                Console.WriteLine("Failed to delete publisher.");
            }
        }
    }
}

