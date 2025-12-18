using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LAB3MongoDB.Models;
using LAB3MongoDB.Data;
using MongoDB.Driver;


namespace LAB3MongoDB.Services
{
    public class PuplisherService
    { private readonly IMongoCollection<Publisher> _publishersCollection;
        public PuplisherService(MongoDbContext context)
        {
            _publishersCollection = context.Publishers;
        }
        // Create Publisher
        public async Task AddPublisherAsync(Publisher publisher)
        {
            await _publishersCollection.InsertOneAsync(publisher);
        }
        // Read All Publishers
        public async Task<List<Publisher>> GetAllPublishersAsync()
        {
            return await _publishersCollection.Find(_ => true).ToListAsync();
        }
        // Read Publisher by ID
        public async Task<Publisher?> GetPublisherByIdAsync(int publisherId)
        {
            return await _publishersCollection.Find(publisher => publisher.PublisherId == publisherId).FirstOrDefaultAsync();
        }
        // Update Publisher
        public async Task<bool> UpdatePublisherAsync(int publisherId, string publisherName, string country)
        {
            var update = Builders<Publisher>.Update
                .Set(publisher => publisher.PublisherName, publisherName)
                .Set(publisher => publisher.Country, country);
            var result = await _publishersCollection.UpdateOneAsync(
                publisher => publisher.PublisherId == publisherId, update);
            return result.ModifiedCount > 0;
        }
        // Delete Publisher
        public async Task<bool> DeletePublisherAsync(int publisherId)
        {
            var result = await _publishersCollection.DeleteOneAsync(
                publisher => publisher.PublisherId == publisherId);
            return result.DeletedCount > 0;
        }
    }
}
