using Microsoft.AspNetCore.Identity;

namespace rsShop.Services.AuthAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
}
