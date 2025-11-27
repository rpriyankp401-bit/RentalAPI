using MongoDB.Driver;
using RentalManagement.Data;
using RentalManagement.Model;

namespace RentalManagement.Repositories
{
    public class AssetRepository:IAssetRepository
    {
        private readonly IMongoCollection<Asset> _assets;

        public AssetRepository(MongoDbContext context)
        {
            _assets = context.Assets;
        }

        public async Task<List<Asset>> GetAvailableAsync()
        {
            return await _assets.Find(a => !a.IsRented).ToListAsync();
        }

        public async Task<List<Asset>> GetByIdsAsync(List<string> ids)
        {
            return await _assets.Find(a => ids.Contains(a.Id)).ToListAsync();
        }

        public async Task MarkAsRentedAsync(List<string> ids)
        {
            var update = Builders<Asset>.Update.Set(x => x.IsRented, true);
            await _assets.UpdateManyAsync(a => ids.Contains(a.Id), update);
        }

        public async Task MarkAsAvailableAsync(List<string> ids)
        {
            var update = Builders<Asset>.Update.Set(x => x.IsRented, false);
            await _assets.UpdateManyAsync(a => ids.Contains(a.Id), update);
        }

        public async Task CreateAsync(Asset asset)
        {
            await  _assets.InsertOneAsync(asset);
        }
    }
}
