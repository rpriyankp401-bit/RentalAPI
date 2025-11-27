using RentalManagement.Model;

namespace RentalManagement.Repositories
{
    public interface IAssetRepository
    {
        Task<List<Asset>> GetAvailableAsync();
        Task<List<Asset>> GetByIdsAsync(List<string> ids);
        Task MarkAsRentedAsync(List<string> ids);
        Task MarkAsAvailableAsync(List<string> ids);
        Task CreateAsync(Asset asset);

    }
}
