

using APPLICATION.Abstractions;
using APPLICATION.Abstractions.IServices;
using APPLICATION.DTOs.Organization;
using APPLICATION.Validators;
using DOMAIN.Entities;
using DOMAIN.enums;
using System;

namespace APPLICATION.UseCases.Organizations.Commands
{
    public record AddOrganizationCommand(string? name ,string? description, OrganizationStatus OrganizationStatus = OrganizationStatus.PRIVATE ) :ICommand<ServiceResponse<OrganizationResponseDTO>>;



    public class AddOrganizationCommandHandler : ICommandHandler<AddOrganizationCommand, ServiceResponse<OrganizationResponseDTO>>
    {

        //private readonly ICommandValidatator<AddOrganizationCommand> _validator;

        private readonly IValidator<AddOrganizationCommand> _validator;
        private readonly IApplictionDBContext _context;
        private readonly IIdentityService _IdentityService;


        public AddOrganizationCommandHandler(IValidator<AddOrganizationCommand> validator
                                            ,IApplictionDBContext context
                                            ,IIdentityService identityService)
        {
            _validator = validator;
            _context = context;
            _IdentityService = identityService;

        }
        public async Task<ServiceResponse<OrganizationResponseDTO>> Handle(AddOrganizationCommand command, CancellationToken token)
        {
            var response = _validator.Validate(command);

            if (!response.IsValid)
            {
                return ServiceResponse<OrganizationResponseDTO>.Fail("validation Error",response.ToDictionary(),400);
            }

            Guid? CurrentUserId = await _IdentityService.CurrentAppUserId();

            if (CurrentUserId is null) {

                return ServiceResponse<OrganizationResponseDTO>.Fail("validation Error", 400);
            }

            Guid OrganizationId = Guid.NewGuid();

            Organization organization = new()
            {

                Id = OrganizationId,
                CreatedOn = DateTime.Now,
                Name = command.name,
                Description = command.description,
                OwnerId = CurrentUserId.Value,
                status = command.OrganizationStatus


            };

            //adding on organization role as an owner


            AppUserRole appUserRole = new()
            {
                Id = Guid.NewGuid(),
                ApplicationUserId = CurrentUserId.Value,
                OrganizationId = OrganizationId,
                OrganizationRole = OrganziatationRoles.OWNER

            };


            await _context.Organizations.AddAsync(organization, token);
            await _context.AppUserRoles.AddAsync(appUserRole, token);

            await _context.SaveChangesAsync();

            var commandResponse = new OrganizationResponseDTO()
            {
                Id = OrganizationId,
                Name = command.name,
                Description = command.description,
                OwnerId = CurrentUserId.Value,
                status = command.OrganizationStatus

            };

            return ServiceResponse<OrganizationResponseDTO>.Ok(commandResponse, "created succesfully");

        }

    }

}
