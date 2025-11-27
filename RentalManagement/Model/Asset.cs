using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RentalManagement.Model
{
    public class Asset
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public bool IsRented { get; set; } = false;
    }
}
