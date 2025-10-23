using APPLICATION.DTOs.Organization;


namespace APPLICATION.Validators.Organizations
{
    public interface ICreateOrganizationValidation
    {
        bool Validate(CreateOrganizationDTO dto);
    }
}
