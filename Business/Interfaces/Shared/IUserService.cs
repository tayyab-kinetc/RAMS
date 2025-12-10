using Business.Dto.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Shared
{
    public interface IUserService
    {
        Task<UserDto?> GetUserAsync(int id, CancellationToken cancellationToken);
        Task<List<UserDto>> GetUsersAsync(CancellationToken cancellationToken);
        Task<UserDto> CreateUserAsync(UserDto userDto, CancellationToken cancellationToken);
        Task<UserDto> UpdateUserAsync(UserDto userDto, CancellationToken cancellationToken);
        Task DeleteUserAsync(int id, CancellationToken cancellationToken);

    }
}
