using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3MongoDB.Models
{
    public class Publisher
    {
     [BsonId]
    public int PublisherId { get; set; }   // ditt numeriska id
    public string PublisherName { get; set; } = "";
    public string Country { get; set; } = "";

}
}
