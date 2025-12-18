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
    public class BookService
    {
        private readonly IMongoCollection<Book> _booksCollection;
        public BookService(MongoDbContext context)
        {
            _booksCollection = context.Books;
        }
        // Create Book
        public async Task AddBookAsync(Book book)
        {
            await _booksCollection.InsertOneAsync(book);
        }
        // Read All Books
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _booksCollection.Find(_ => true).ToListAsync();
        }
        // Read Book by ISBN13
        public async Task<Book?> GetBookByIsbn13Async(string isbn13)
        { 
            return await  _booksCollection.Find(book => book.Isbn13 == isbn13).FirstOrDefaultAsync();
        }
        // Update Book
        public async Task<bool> UpdateBookAsync(string isbn13, string title, string language, decimal price, DateTime publishDate, int authorId, int publisherId)
        {
            var update = Builders<Book>.Update
                .Set(book => book.Title, title)
                .Set(book => book.Language, language)
                .Set(book => book.Price, price)
                .Set(book => book.PublishDate, publishDate)
                .Set(book => book.AuthorId, authorId)
                .Set(book => book.PublisherId, publisherId);
            var result = await _booksCollection.UpdateOneAsync(
                book => book.Isbn13 == isbn13, update);
            return result.ModifiedCount > 0;
        }
        // Delete Book
        public async Task<bool> DeleteBookAsync(string isbn13)
        {
            var result = await _booksCollection.DeleteOneAsync(
                book => book.Isbn13 == isbn13);
            return result.DeletedCount > 0;
        }




    }
}
