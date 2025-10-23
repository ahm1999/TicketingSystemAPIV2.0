using APPLICATION.Abstractions.IServices;
using DOMAIN.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace INFRASTRUCTURE.Sevices
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AuthUser> _userManeger;
        private readonly ApplicationDBcontext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public IdentityService(UserManager<AuthUser> userManager,IHttpContextAccessor httpContextAccessor, ApplicationDBcontext context)
        {
            _userManeger = userManager;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<Guid?> CurrentAppUserId()
        {
            var user =  await _context.Users.FirstOrDefaultAsync(u => u.Id == CurrentUserId());

            if (user is null)
            {
                return null;
            }
            else return user.UserId;
        }

        public string CurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext.User;

            if (user is null) {
                return String.Empty;
            }

            return _userManeger.GetUserId(user)??String.Empty;
        }

        public async Task<bool> HasDomainUserAsync(string authUserId, CancellationToken token)
        {
            return await _context.Users.Where(u => u.Id == authUserId && u.User != null).AnyAsync(token);
        }

        public async Task SetAppUserIdAsync(string authUserId,Guid AppUserId, CancellationToken token)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == authUserId,token);

            if (user is null) {
                return;
            }
            user.UserId = AppUserId;

            await _context.SaveChangesAsync(token);
        }
    }
}
