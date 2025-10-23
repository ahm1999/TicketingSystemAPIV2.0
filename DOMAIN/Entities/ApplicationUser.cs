

namespace DOMAIN.Entities
{
    public class ApplicationUser:BaseEntity
    {

        public ICollection<Organization>? Organizations { get; set; }

        public ICollection<AppUserRole>? UserRoles { get; set; }
    }
}
