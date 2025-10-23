
using DOMAIN.Entities;

namespace APPLICATION.Abstractions
{
    public interface IApplictionDBContext
    {

        DbSet<ApplicationUser> ApplicationUsers { get; } 
        DbSet<Ticket> Tickets {get; } 
        DbSet<Organization> Organizations {get; }

        DbSet<AppUserRole> AppUserRoles { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
