
using DOMAIN.Entities;
using Microsoft.AspNetCore.Identity;

namespace INFRASTRUCTURE
{
    public class AuthUser:IdentityUser
    {
        public Guid? UserId { get; set; }

        public ApplicationUser? User { get; set; }
    }
}
