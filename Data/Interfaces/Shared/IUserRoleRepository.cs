using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Shared
{
    public interface IUserRoleRepository
    {
        Task AddAsync(UserRole userRole, CancellationToken cancellationToken);
    }
}
