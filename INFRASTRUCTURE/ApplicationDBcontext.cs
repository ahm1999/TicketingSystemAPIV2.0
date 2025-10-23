using APPLICATION.Abstractions;
using DOMAIN.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ClientModel.Primitives;


namespace INFRASTRUCTURE
{
    public class ApplicationDBcontext : IdentityDbContext<AuthUser>, IApplictionDBContext
    {

        public ApplicationDBcontext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<Organization> Organizations { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        public DbSet<AppUserRole> AppUserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>()
                    .HasMany(u => u.Organizations)           // navigation property in ApplicationUser
                    .WithOne(o => o.Owner)                   // navigation property in Organization
                    .HasForeignKey(o => o.OwnerId);

            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.UserRoles)
                .WithOne(ur => ur.ApplicationUser)
                .HasForeignKey(ur => ur.ApplicationUserId);

            modelBuilder.Entity<Organization>()
                .HasMany(u => u.UserRoles)
                .WithOne(ur => ur.Organization)
                .HasForeignKey(ur => ur.OrganizationId);



        }
    }
}
