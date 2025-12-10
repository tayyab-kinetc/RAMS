using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Shared
{
    public interface IUserSessionRepository
    {
        Task AddAsync(UserSession session, CancellationToken cancellationToken);
        Task UpdateAsync(UserSession session, CancellationToken cancellationToken);
        Task<UserSession?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
        Task<UserSession?> GetByIdAsync(int sessionId, CancellationToken cancellationToken);
        Task<List<UserSession>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken);
    }
}
