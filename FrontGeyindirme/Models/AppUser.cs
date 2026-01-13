using Microsoft.AspNetCore.Identity;

namespace FrontGeyindirme.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
