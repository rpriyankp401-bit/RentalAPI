using AspNetCore.Identity.MongoDbCore.Models;
using System;

namespace RentalManagement.Model
{
    public class ApplicationUser : MongoIdentityUser<Guid>
    {
        // You can add custom fields here later if needed
        // public string FullName { get; set; }
    }
}
