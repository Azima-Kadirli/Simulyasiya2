using Microsoft.AspNetCore.Identity;

namespace Simulyasiya2.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
