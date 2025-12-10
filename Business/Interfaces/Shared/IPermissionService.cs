using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Shared
{
    public interface IPermissionService
    {
        Task<List<string>> GetUserPermissionsAsync(int userId, CancellationToken cancellationToken);
        Task<bool> HasPermissionAsync(int userId, string permission, CancellationToken cancellationToken);
    }
}
