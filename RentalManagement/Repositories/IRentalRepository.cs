using RentalManagement.Model;

namespace RentalManagement.Repositories
{
    public interface  IRentalRepository
    {
        Task<List<Rental>> GetAllAsync();
        Task<List<Rental>> GetByEmployeeAsync(string employeeId);
        Task<Rental?> GetByIdAsync(string id);
        Task CreateAsync(Rental rental);
        Task UpdateStatusAsync(string id, RentalStatus status);
    }
}
