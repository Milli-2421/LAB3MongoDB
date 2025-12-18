using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3MongoDB.Models
{
    public class Author
    {
        [BsonId]
        public int AuthorId { get; set; }   // ditt numeriska id

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public String Nationality { get; set; } = "";
    }
}