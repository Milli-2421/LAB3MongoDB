using LAB3MongoDB.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3MongoDB.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;
        public MongoDbContext(string connectionstring, string databasename)
        {
            var client = new MongoClient(connectionstring);
            _db = client.GetDatabase(databasename);
        }

        public IMongoCollection<Book> Books =>
            _db.GetCollection<Book>("Books");

        public IMongoCollection<Author> Authors =>
            _db.GetCollection<Author>("Authors");

        public IMongoCollection<Publisher> Publishers =>
    _db.GetCollection<Publisher>("Publishers");


    }
}
