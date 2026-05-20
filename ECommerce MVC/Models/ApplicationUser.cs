using Microsoft.AspNetCore.Identity;

namespace ECommerce_MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
