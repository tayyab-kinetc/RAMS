using Business.Dto.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Shared
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
        Task<UserRegisterDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken); // new
    }
}
