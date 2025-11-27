using Microsoft.AspNetCore.Identity;
using RentalManagement.Model;
using MongoDB.Driver;

namespace RentalManagement.Data
{
    public class MongoSeedData
    {
        public static async Task SeedUsersAndRoles(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {

            if (!await roleManager.RoleExistsAsync("Employee"))
                await roleManager.CreateAsync(new ApplicationRole { Name = "Employee" });

            if (!await roleManager.RoleExistsAsync("AssetManager"))
                await roleManager.CreateAsync(new ApplicationRole { Name = "AssetManager" });


            if (await userManager.FindByEmailAsync("manager@test.com") == null)
            {
                var manager = new ApplicationUser
                {
                    UserName = "manager@test.com",
                    Email = "manager@test.com"
                };

                var result = await userManager.CreateAsync(manager, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(manager, "AssetManager");
                }
            }

            if (await userManager.FindByEmailAsync("employee@test.com") == null)
            {
                var employee = new ApplicationUser
                {
                    UserName = "employee@test.com",
                    Email = "employee@test.com"
                };

                var result = await userManager.CreateAsync(employee, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(employee, "Employee");
                }
            }
        }

        public static void SeedAssets(MongoDbContext context)
        {
            if (context.Assets.CountDocuments(_ => true) > 0) return;

            var assets = new List<Asset>();

            for (int i = 1; i <= 100; i++)
            {
                assets.Add(new Asset
                {
                    Name = $"Asset-{i}",
                    IsRented = false
                });
            }

            context.Assets.InsertMany(assets);
        }
    }
}
