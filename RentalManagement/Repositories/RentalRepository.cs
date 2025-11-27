using MongoDB.Driver;
using RentalManagement.Data;
using RentalManagement.Model;

namespace RentalManagement.Repositories
{
    public class RentalRepository:IRentalRepository
    {
        private readonly IMongoCollection<Rental> _rentals;

        public RentalRepository(MongoDbContext context)
        {
            _rentals = context.Rentals;
        }

        public async Task<List<Rental>> GetAllAsync()
        {
            return await _rentals.Find(_ => true).ToListAsync();
        }

        public async Task<List<Rental>> GetByEmployeeAsync(string employeeId)
        {
            return await _rentals.Find(r => r.EmployeeId == employeeId).ToListAsync();
        }

        public async Task<Rental?> GetByIdAsync(string id)
        {
            return await _rentals.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Rental rental)
        {
            await _rentals.InsertOneAsync(rental);
        }

        public async Task UpdateStatusAsync(string id, RentalStatus status)
        {
            var update = Builders<Rental>.Update.Set(r => r.Status, status);
            await _rentals.UpdateOneAsync(r => r.Id == id, update);
        }
    }
}
