using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RentalManagement.Model
{
    public class Rental
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = default!;
        public string EmployeeId { get; set; } = default!;
        public List<string> AssetIds { get; set; } = new();
        public DateTime ExpectedReturnDate { get; set; }
        public RentalStatus Status { get; set; } = RentalStatus.Pending;
    }

    public enum RentalStatus
    {
        Pending,
        Confirmed,
        Returned
    }
}
