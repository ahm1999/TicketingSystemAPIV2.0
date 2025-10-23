using APPLICATION.Abstractions;

using APPLICATION.Abstractions.IServices;
using DOMAIN.Entities;

namespace APPLICATION.UseCases.ApplicatioUser.Commands
{
    public record CreateApplicationUserCommand:ICommand<ServiceResponse<ApplicationUser>>;


    public class CreateApplicationUserCommandHandler : ICommandHandler<CreateApplicationUserCommand, ServiceResponse<ApplicationUser>>
    {
        private readonly IApplictionDBContext _context;
        private readonly IIdentityService _IdentityService;

        public CreateApplicationUserCommandHandler(IApplictionDBContext context,IIdentityService userManeger)
        {
            _context = context;
            _IdentityService = userManeger;
        }
        public async Task<ServiceResponse<ApplicationUser>> Handle(CreateApplicationUserCommand command, CancellationToken token)
        {
            string CurrentUserId =  _IdentityService.CurrentUserId();


            if (await _IdentityService.HasDomainUserAsync(CurrentUserId,token))
            { 
                return ServiceResponse<ApplicationUser>.Fail("User Already registerd", 400);
            }

            var AppUserId = Guid.NewGuid();

            var applicationUser = new ApplicationUser()
            {
                Id = AppUserId

            };
            await _context.ApplicationUsers.AddAsync(applicationUser);

            await _context.SaveChangesAsync(token);
            await _IdentityService.SetAppUserIdAsync(CurrentUserId,AppUserId, token);

            

            return ServiceResponse<ApplicationUser>.Ok(applicationUser, "User Created Succesfully");


        }
    }



}
