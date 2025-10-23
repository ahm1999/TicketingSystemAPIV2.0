using DOMAIN.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Entities
{
    public  class AppUserRole:BaseEntity
    {

        public Guid ApplicationUserId  { get; set; }
        public Guid OrganizationId  { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }

        public Organization? Organization { get; set; }
        public OrganziatationRoles OrganizationRole { get; set; } = OrganziatationRoles.USER;
    }
}
