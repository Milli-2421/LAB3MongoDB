using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using LAB3MongoDB.Configuration;
using LAB3MongoDB.Data;
using LAB3MongoDB.Models;
using LAB3MongoDB.Services;
using LAB3MongoDB.Menus;
using MongoDB.Driver;

namespace LAB3MongoDB
{
    internal class Program
    {
        static void Main(string[] args)
        {
         var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            var mongoConnectionString = config.GetSection("MongoDBSettings:ConnectionString").Value;
            var mongoDatabaseName = config.GetSection("MongoDBSettings:DatabaseName").Value;
            Console.WriteLine("MongoDB Connection String: " + mongoConnectionString);
            Console.WriteLine("MongoDB Database Name: " + mongoDatabaseName);




        }
    }
}
