using MongoDB.Driver;
using RentalManagement.Model;


namespace RentalManagement.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDbSettings:ConnectionString"]);
            _database = client.GetDatabase(config["MongoDbSettings:DatabaseName"]);
        }

        public IMongoCollection<Asset> Assets =>
            _database.GetCollection<Asset>("Assets");

        public IMongoCollection<Rental> Rentals =>
            _database.GetCollection<Rental>("Rentals");
    }
}
