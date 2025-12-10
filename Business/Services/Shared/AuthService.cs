using Business.Dto.Shared;
using Business.Interfaces.Shared;
using Common.Helpers;
using Data.Entities;
using Data.Interfaces.Shared;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Business.Services.Shared
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IUserSessionRepository _sessionRepo;
        private readonly JwtSettings _jwtSettings;
        private readonly IUserRoleRepository _userRoleRepo;
        private readonly IPermissionService _permissionRepo;


        public AuthService(
            IUserRepository userRepo,
            IUserSessionRepository sessionRepo,
            IUserRoleRepository userRole,
            IPermissionService permissionRepo,
            IOptions<JwtSettings> jwtOptions)
        {
            _userRepo = userRepo;
            _sessionRepo = sessionRepo;
            _userRoleRepo = userRole;
            _permissionRepo = permissionRepo;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepo.GetByUsernameAsync(request.Email, cancellationToken);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid username or password");

            // generate tokens
            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            var permissions = await GetUserPermissionsAsync(user.UserId, cancellationToken);

            var accessToken = GenerateJwtToken(user, roles, permissions);
            var refreshToken = Guid.NewGuid().ToString();

            // save refresh token
            var session = new UserSession
            {
                UserId = user.UserId,
                RefreshToken = refreshToken,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };
            await _sessionRepo.AddAsync(session, cancellationToken);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                UserId = user.UserId,
                Username = user.Username,
                Roles = roles,
                Permissions = permissions
            };
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            var session = await _sessionRepo.GetByRefreshTokenAsync(refreshToken, cancellationToken);
            if (session == null || !session.IsActive || session.ExpiryDate < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token");

            var user = await _userRepo.GetByIdAsync(session.UserId, cancellationToken);
            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            // generate new tokens
            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            var permissions = await GetUserPermissionsAsync(user.UserId, cancellationToken);



            var accessToken = GenerateJwtToken(user, roles, permissions);
            var newRefreshToken = Guid.NewGuid().ToString();

            // deactivate old session and add new
            session.IsActive = false;
            await _sessionRepo.UpdateAsync(session, cancellationToken);

            var newSession = new UserSession
            {
                UserId = user.UserId,
                RefreshToken = newRefreshToken,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };
            await _sessionRepo.AddAsync(newSession, cancellationToken);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                UserId = user.UserId,
                Username = user.Username,
                Roles = roles,
                Permissions = permissions
            };
        }

        private string GenerateJwtToken(User user, List<string> roles, List<string> permissions)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
        new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // ✅ NEW: Add permissions as claims
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<UserRegisterDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            // check if username/email exists
            var existingUser = await _userRepo.GetByUsernameAsync(request.Username, cancellationToken);
            if (existingUser != null)
                throw new Exception("Username already exists");

            existingUser = (await _userRepo.GetAllAsync(cancellationToken))
                           .FirstOrDefault(u => u.Email == request.Email);
            if (existingUser != null)
                throw new Exception("Email already registered");

            // hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var passwordSalt = ""; // optional, can leave blank if using BCrypt

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            // save user
            await _userRepo.AddAsync(user, cancellationToken);

            // assign role
            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = request.RoleId,
                AssignedDate = DateTime.UtcNow
            };

            await _userRoleRepo.AddAsync(userRole, cancellationToken);

            // return DTO
            return new UserRegisterDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        private async Task<List<string>> GetUserPermissionsAsync(int userId, CancellationToken cancellationToken)
        {
            // You'll need to inject AppDbContext or create a PermissionRepository
            // For now, using direct DbContext query
            return await  _permissionRepo.GetUserPermissionsAsync(userId, cancellationToken);
        }
    }
}
