
using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPLICATION.Abstractions.IServices
{
    public interface IIdentityService
    {
        string CurrentUserId ();

        Task<Guid?> CurrentAppUserId();

        Task<bool> HasDomainUserAsync(string authUserId,CancellationToken token);

        Task SetAppUserIdAsync(string authUserId, Guid AppUserId, CancellationToken token);
    }
}
