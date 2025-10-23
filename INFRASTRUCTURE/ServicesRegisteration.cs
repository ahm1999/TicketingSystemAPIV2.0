using APPLICATION.Abstractions;
using APPLICATION.Abstractions.IServices;
using INFRASTRUCTURE.Sevices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Principal;


namespace INFRASTRUCTURE
{
    public static class ServicesRegisteration
    {

        public static void RegisterDB(this IServiceCollection services, IConfiguration configuration) {

            services.AddDbContext<ApplicationDBcontext>(options => options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

            services.AddScoped<IApplictionDBContext>(provider => provider.GetRequiredService<ApplicationDBcontext>());
        }


        public static void EntitiesServices(this IServiceCollection services) {

            services.AddScoped<IIdentityService, IdentityService>();
        
        }
    }
}
