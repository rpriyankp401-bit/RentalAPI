using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RentalManagement.DTO;
using RentalManagement.Model;
using RentalManagement.Repositories;

namespace RentalManagement.Controllers
{
    [Authorize(Roles = "AssetManager")]
    [ApiController]
    [Route("api/assetmanager")]
    public class AssetManagerController : ControllerBase
    {
        private readonly IAssetRepository _assetRepo;
        private readonly IRentalRepository _rentalRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssetManagerController(
            IAssetRepository assetRepo,
            IRentalRepository rentalRepo,
            UserManager<ApplicationUser> userManager)
        {
            _assetRepo = assetRepo;
            _rentalRepo = rentalRepo;
            _userManager = userManager;
        }

        [HttpGet("assets/available")]
        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _assetRepo.GetAvailableAsync();
            return Ok(assets);
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignAssets([FromBody] AssignRentalDto model)
        {
            if (model == null)
                return BadRequest("Invalid payload.");

            if (model.ExpectedReturnDate <= DateTime.UtcNow)
                return BadRequest("Return date must be in the future.");

            var employee = await _userManager.FindByIdAsync(model.EmployeeId);
            if (employee == null)
                return BadRequest("Invalid Employee.");

            var assets = await _assetRepo.GetByIdsAsync(model.AssetIds);

            if (assets.Count != model.AssetIds.Count)
                return BadRequest("One or more assets not found.");

            if (assets.Any(a => a.IsRented))
                return BadRequest("One or more selected assets are already rented.");

            var rental = new Rental
            {
                EmployeeId = model.EmployeeId,
                AssetIds = model.AssetIds,
                ExpectedReturnDate = model.ExpectedReturnDate,
                Status = RentalStatus.Pending
            };

            await _rentalRepo.CreateAsync(rental);
            await _assetRepo.MarkAsRentedAsync(model.AssetIds);

            return Ok(new
            {
                Message = "Assets assigned successfully",
                RentalId = rental.Id
            });
        }


        [HttpPost("return/{id}")]
        public async Task<IActionResult> ReturnAsset(string id)
        {
            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental == null)
                return NotFound("Rental not found.");

            if (rental.Status == RentalStatus.Returned)
                return BadRequest("Rental already returned.");

            await _assetRepo.MarkAsAvailableAsync(rental.AssetIds);
            await _rentalRepo.UpdateStatusAsync(id, RentalStatus.Returned);

            return Ok("Assets returned successfully");
        }

        [HttpGet("rentals")]
        public async Task<IActionResult> GetAllRentals()
        {
            var rentals = await _rentalRepo.GetAllAsync();
            var result = new List<object>();

            foreach (var rental in rentals)
            {
                var assets = await _assetRepo.GetByIdsAsync(rental.AssetIds);

                ApplicationUser? employee = null;
                if (!string.IsNullOrEmpty(rental.EmployeeId))
                    employee = await _userManager.FindByIdAsync(rental.EmployeeId);

                result.Add(new
                {
                    rental.Id,
                    EmployeeId = rental.EmployeeId,
                    EmployeeEmail = employee?.Email,
                    Status = rental.Status.ToString(),
                    rental.ExpectedReturnDate,
                    IsDue = rental.ExpectedReturnDate < DateTime.UtcNow &&
                            rental.Status != RentalStatus.Returned,
                    Assets = assets
                });
            }

            return Ok(result);
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
        {
            var users = _userManager.Users.ToList();
            var employees = new List<object>();

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Employee"))
                {
                    employees.Add(new
                    {
                        Id = user.Id.ToString(),   
                        user.Email,
                        user.UserName
                    });
                }
            }

            return Ok(employees);
        }

        [HttpPost("assets")]
        public async Task<IActionResult> CreateAsset([FromBody] AssetCreateDto model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Asset name is required.");

            var newAsset = new Asset
            {
                Name = model.Name,
                IsRented = false
            };

            await _assetRepo.CreateAsync(newAsset);

            return Ok(new
            {
                Message = "Asset created successfully",
                AssetId = newAsset.Id,
                Name = newAsset.Name
            });
        }
    }
}
