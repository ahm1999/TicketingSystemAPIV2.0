
using DOMAIN.enums;

namespace DOMAIN.Entities
{
    public class Organization:BaseEntity
    {

        public string? Name { get; set; }
        public string? Description { get; set; }

        public OrganizationStatus status {get;set;}
        
        public ICollection<AppUserRole>?  UserRoles { get; set; }

        public Guid OwnerId { get; set; }

        public ApplicationUser? Owner { get; set; }
    }
}
