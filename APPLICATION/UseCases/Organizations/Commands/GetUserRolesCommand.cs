
using APPLICATION.Abstractions;
using APPLICATION.Abstractions.IServices;
using APPLICATION.DTOs.AppUserRoles;
using System.Windows.Input;

namespace APPLICATION.UseCases.Organizations.Commands
{
    public record GetUserRolesCommand():ICommand<ServiceResponse<List<RoleResponseDTO>>>;


    public class GetUserRolesCommandHandler : ICommandHandler<GetUserRolesCommand, ServiceResponse<List<RoleResponseDTO>>>
    {
        private readonly IIdentityService _identityService;
        private readonly IApplictionDBContext _context;

        public GetUserRolesCommandHandler(IIdentityService identityService, IApplictionDBContext context)
        {
            _identityService = identityService;
            _context = context;
        }
        public async Task<ServiceResponse<List<RoleResponseDTO>>> Handle(GetUserRolesCommand command, CancellationToken token)
        {
            Guid? AppUserId = await _identityService.CurrentAppUserId();

            if (AppUserId is null) {

                return ServiceResponse<List<RoleResponseDTO>>.Fail("Validation Error");
            }

            var response =  await _context.AppUserRoles
                        .Where(ur => ur.ApplicationUserId == AppUserId)
                        .Select(ur => new RoleResponseDTO()
                        {
                            Id = ur.Id,
                            OrganizationName = ur.Organization!.Name,
                            Role = ur.OrganizationRole
                        })
                        .ToListAsync(token);

            return ServiceResponse<List<RoleResponseDTO>>.Ok(response, "Retrieved Succsefully");

        }
    }
}
