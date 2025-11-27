namespace RentalManagement.DTO
{
    public class AssignRentalDto
    {
        public string EmployeeId { get; set; } = default!;
        public List<string> AssetIds { get; set; } = new();
        public DateTime ExpectedReturnDate { get; set; }
    }
}
