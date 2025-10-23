using DOMAIN.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPLICATION.DTOs.Organization
{
    public class CreateOrganizationDTO
    {
        public string? name { get; set; }
        public string? description { get; set; }
        public OrganizationStatus Status { get; set; } = OrganizationStatus.PRIVATE;

    }
}
