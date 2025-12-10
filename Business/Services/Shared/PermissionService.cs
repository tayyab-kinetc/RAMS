using Business.Interfaces.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services.Shared
{
    public class PermissionService : IPermissionService
    {
        private readonly Data.AppDbContext _context;

        public PermissionService(Data.AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetUserPermissionsAsync(int userId, CancellationToken cancellationToken)
        {
            var permissions = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Join(_context.RolePermissions,
                    ur => ur.RoleId,
                    rp => rp.RoleId,
                    (ur, rp) => rp.PermissionId)
                .Join(_context.Permissions,
                    permId => permId,
                    p => p.PermissionId,
                    (permId, p) => p.PermissionName)
                .Distinct()
                .ToListAsync(cancellationToken);

            return permissions;
        }

        public async Task<bool> HasPermissionAsync(int userId, string permission, CancellationToken cancellationToken)
        {
            var hasPermission = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Join(_context.RolePermissions,
                    ur => ur.RoleId,
                    rp => rp.RoleId,
                    (ur, rp) => rp.PermissionId)
                .Join(_context.Permissions,
                    permId => permId,
                    p => p.PermissionId,
                    (permId, p) => p.PermissionName)
                .AnyAsync(p => p == permission, cancellationToken);

            return hasPermission;
        }
    }
}
