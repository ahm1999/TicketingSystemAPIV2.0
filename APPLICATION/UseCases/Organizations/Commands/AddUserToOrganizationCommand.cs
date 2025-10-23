
using APPLICATION.Abstractions;
using APPLICATION.Abstractions.IServices;
using APPLICATION.DTOs.AppUserRoles;
using APPLICATION.DTOs.Organization;
using DOMAIN.Entities;
using DOMAIN.enums;

namespace APPLICATION.UseCases.Organizations.Commands
{
    public record AddUserToOrganizationCommand(Guid OrganizationId,Guid AppUserId,OrganziatationRoles OrganziatationRoles):ICommand<ServiceResponse<RoleResponseDTO>>;


    public class AddUserToOrganizationCommandHandler : ICommandHandler<AddUserToOrganizationCommand, ServiceResponse<RoleResponseDTO>>
    {
        private readonly IApplictionDBContext _dbContext;
        private readonly IIdentityService _IdentityService;


        public AddUserToOrganizationCommandHandler(IApplictionDBContext context, IIdentityService identityService)
        {
            _dbContext = context;
            _IdentityService = identityService;
        }
        public async Task<ServiceResponse<RoleResponseDTO>> Handle(AddUserToOrganizationCommand command, CancellationToken token)
        {
            //check is the current user allowed to set user 

            if (command.OrganziatationRoles == OrganziatationRoles.OWNER) {
                return ServiceResponse<RoleResponseDTO>.Fail("validation Error", 400);

            }

            Guid? CurrentUserId = await _IdentityService.CurrentAppUserId();

            if (CurrentUserId is null)
            {

                return ServiceResponse<RoleResponseDTO>.Fail("validation Error", 400);
            }

            var CurrentUser = await _dbContext.ApplicationUsers
                                              .Include(au =>
                                                        au.UserRoles!.Where(au => au.OrganizationId == command.OrganizationId)
                                                        )
                                              .FirstOrDefaultAsync(au => au.Id == CurrentUserId);


            if (CurrentUser is null)
            {

                return ServiceResponse<RoleResponseDTO>.Fail("validation Error", 400);
            }


            // get Current Roles

            if (!CurrentUser.UserRoles!.Any(ur =>
                ur.OrganizationRole == OrganziatationRoles.ADMIN ||
                ur.OrganizationRole == OrganziatationRoles.OWNER))
            {
                // user is neither ADMIN nor OWNER
                return ServiceResponse<RoleResponseDTO>.Fail("You are not authorized to add users to this organization.", 403);
            }


            //get user and organization by Id

            var organization = await _dbContext.Organizations.FirstOrDefaultAsync(o => o.Id == command.OrganizationId);
            var appUser = await _dbContext.ApplicationUsers.FirstOrDefaultAsync(au => au.Id == command.AppUserId);

            if (appUser is null || organization is null)
            {
                return ServiceResponse<RoleResponseDTO>.Fail("user or organization Doesn't exist");
            }


            if (await _dbContext.AppUserRoles
                    .AnyAsync(ur => ur.ApplicationUserId == command.AppUserId &&
                                    ur.OrganizationId == command.OrganizationId, token))
            {
                return ServiceResponse<RoleResponseDTO>.Fail("User is already a member of this organization.", 400);
            }



            //adding the user to organization

            var NewUserRole = new AppUserRole(){
            
                Id = Guid.NewGuid(),
                ApplicationUserId = command.AppUserId,

                OrganizationId = command.OrganizationId,
                OrganizationRole = command.OrganziatationRoles,
                CreatedOn = DateTime.Now
                
            };

            _dbContext.AppUserRoles.Add(NewUserRole);

            await _dbContext.SaveChangesAsync(token);

            var roleDto = new RoleResponseDTO() { 
                
                Id = NewUserRole.Id,
                OrganizationName = organization.Name,
                Role = NewUserRole.OrganizationRole


            };


            return ServiceResponse<RoleResponseDTO>.Ok(roleDto, "User added successfully");







        }
    }

}
