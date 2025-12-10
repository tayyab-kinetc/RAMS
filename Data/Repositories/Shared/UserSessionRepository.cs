using Data.Entities;
using Data.Interfaces.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.Shared
{
    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly AppDbContext _context;

        public UserSessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserSession session, CancellationToken cancellationToken)
        {
            await _context.UserSessions.AddAsync(session, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(UserSession session, CancellationToken cancellationToken)
        {
            _context.UserSessions.Update(session);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<UserSession?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            return await _context.UserSessions
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.RefreshToken == refreshToken, cancellationToken);
        }

        public async Task<UserSession?> GetByIdAsync(int sessionId, CancellationToken cancellationToken)
        {
            return await _context.UserSessions
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken);
        }

        public async Task<List<UserSession>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.UserSessions
                .Where(s => s.UserId == userId)
                .ToListAsync(cancellationToken);
        }
    }
}
