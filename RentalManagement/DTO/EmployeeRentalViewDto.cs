using RentalManagement.Model;

namespace RentalManagement.DTO
{
    public class EmployeeRentalViewDto
    {
        public string RentalId { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime ExpectedReturnDate { get; set; }
        public bool IsDue { get; set; }
        public List<Asset> Assets { get; set; } = new();
    }
}
