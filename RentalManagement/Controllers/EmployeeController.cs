using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RentalManagement.DTO;
using RentalManagement.Model;
using RentalManagement.Repositories;

namespace RentalManagement.Controllers
{
    [Authorize(Roles = "Employee")]
    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly IAssetRepository _assetRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeController(
            IRentalRepository rentalRepo,
            UserManager<ApplicationUser> userManager,
            IAssetRepository assetRepo)
        {
            _rentalRepo = rentalRepo;
            _userManager = userManager;
            _assetRepo = assetRepo;
        }

        [HttpGet("rentals")]
        public async Task<IActionResult> GetMyRentals()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var rentals = await _rentalRepo.GetByEmployeeAsync(user.Id.ToString());

            var result = new List<EmployeeRentalViewDto>();

            foreach (var rental in rentals)
            {
                var assets = await _assetRepo.GetByIdsAsync(rental.AssetIds);

                result.Add(new EmployeeRentalViewDto
                {
                    RentalId = rental.Id,
                    Status = rental.Status.ToString(),
                    ExpectedReturnDate = rental.ExpectedReturnDate,
                    IsDue = rental.ExpectedReturnDate < DateTime.UtcNow &&
                            rental.Status != RentalStatus.Returned,
                    Assets = assets
                });
            }

            return Ok(result);
        }

        [HttpPost("confirm/{id}")]
        public async Task<IActionResult> ConfirmRental(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental == null)
                return NotFound("Rental not found.");

            if (rental.EmployeeId != user.Id.ToString())
                return Forbid("You are not allowed to confirm this rental.");

            if (rental.Status == RentalStatus.Returned)
                return BadRequest("Rental already returned.");

            if (rental.Status == RentalStatus.Confirmed)
                return BadRequest("Rental already confirmed.");

            await _rentalRepo.UpdateStatusAsync(id, RentalStatus.Confirmed);

            return Ok("Rental confirmed successfully.");
        }
    }
}
