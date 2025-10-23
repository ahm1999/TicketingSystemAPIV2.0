using DOMAIN.enums;


namespace APPLICATION.DTOs.Organization
{
    public class OrganizationResponseDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public OrganizationStatus status { get; set; }


        public Guid OwnerId { get; set; }
        public Guid Id { get;  set; }
    }
}
