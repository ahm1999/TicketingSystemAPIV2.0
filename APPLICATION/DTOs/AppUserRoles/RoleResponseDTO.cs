using DOMAIN.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPLICATION.DTOs.AppUserRoles
{
    public class RoleResponseDTO
    {

        public Guid Id { get; set; }

        public string? OrganizationName { get; set; }

        public OrganziatationRoles Role { get; set; }
    }
}
