using Microsoft.AspNetCore.Identity;

namespace Student_Management.Data
{
    public class ApplicationUser : IdentityUser

    {
        public string Name { get; set; }
    }
}
