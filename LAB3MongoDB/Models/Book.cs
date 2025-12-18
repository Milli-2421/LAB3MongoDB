using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3MongoDB.Models
{
    public class Book
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // Ditt "business-id"
        public string Isbn13 { get; set; } = "";

        public string Title { get; set; } = "";
        public string Language { get; set; } = "";
        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }

        public int AuthorId { get; set; }
        public int PublisherId { get; set; }
    }
}