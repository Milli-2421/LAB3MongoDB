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
    public class AuthorService
    {

        private readonly IMongoCollection<Author> _authorsCollection;
        public AuthorService(MongoDbContext context)
        {
            _authorsCollection = context.Authors;
        }

        // Create Authors
        public async Task CreateAuthorAsync(Author author)
        {
            await _authorsCollection.InsertOneAsync(author);
        }

        // Read All Authors
        public async Task<List<Author>> GetAllAuthorsAsync()
        {
            return await _authorsCollection.Find(_ => true).ToListAsync();
        }

        // Read Author by ID
        public async Task<Author?> GetAuthorByIdAsync(int authorId)
        {
            return await _authorsCollection.Find(author => author.AuthorId == authorId).FirstOrDefaultAsync();
        }
        // Update Author
        public async Task<bool> UpdateAuthorAsync(int authorId, string firstname, string lastname, string nationality)
        {             var update = Builders<Author>.Update
                .Set(author => author.FirstName, firstname)
                .Set(author => author.LastName, lastname)
                .Set(author => author.Nationality, nationality);
            var result = await _authorsCollection.UpdateOneAsync(
                author => author.AuthorId == authorId, update);

            return result.ModifiedCount > 0;

        }

       

        // Delete Author    
        public async Task <bool> DeleteAuthorAsync(int authorId)
        {
            var resultat= await _authorsCollection.DeleteOneAsync(
                author => author.AuthorId == authorId);
            return resultat.DeletedCount > 0;

        }
    }
}
