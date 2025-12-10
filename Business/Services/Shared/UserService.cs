using Business.Dto.Shared;
using Business.Interfaces.Shared;
using Data.Entities;
using Data.Interfaces.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services.Shared
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository repo, ILogger<UserService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<List<UserDto>> GetUsersAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("GetUsersAsync called");
            var users = await _repo.GetAllAsync(cancellationToken);
            return users.Select(MapToDto).ToList();
        }

        public async Task<UserDto?> GetUserAsync(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("GetUserAsync {Id}", id);
            var user = await _repo.GetByIdAsync(id, cancellationToken);
            return user is null ? null : MapToDto(user);
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto, CancellationToken cancellationToken)
        {
            var entity = MapToEntity(userDto);
            // ensure no default id conflict; DB will often populate identity
            await _repo.AddAsync(entity, cancellationToken);

            _logger.LogInformation("Created user with DB id {Id}", GetEntityId(entity));
            return MapToDto(entity);
        }

        public async Task<UserDto> UpdateUserAsync(UserDto userDto, CancellationToken cancellationToken)
        {
            var existing = await _repo.GetByIdAsync(userDto.Id, cancellationToken);
            if (existing == null)
            {
                _logger.LogWarning("Update failed; user {Id} not found", userDto.Id);
                throw new KeyNotFoundException("User not found");
            }

            // update fields
            existing.FirstName = userDto.Name;
            existing.Email = userDto.Email;

            await _repo.UpdateAsync(existing, cancellationToken);
            _logger.LogInformation("Updated user {Id}", GetEntityId(existing));
            return MapToDto(existing);
        }

        public async Task DeleteUserAsync(int id, CancellationToken cancellationToken)
        {
            var existing = await _repo.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                _logger.LogWarning("Delete failed; user {Id} not found", id);
                throw new KeyNotFoundException("User not found");
            }

            await _repo.DeleteAsync(existing, cancellationToken);
            _logger.LogInformation("Deleted user {Id}", id);
        }

        // Mapping helpers: adapt if entity's key is UserId instead of Id
        private static UserDto MapToDto(User u)
        {
            return new UserDto
            {
                Id = GetEntityId(u), // maps entity key to DTO Id
                Name = u.FirstName,
                Email = u.Email
            };
        }

        private static User MapToEntity(UserDto dto)
        {
            return new User
            {
                FirstName = dto.Name,
                Email = dto.Email
            };
        }

        private static int GetEntityId(User u)
        {
            // If your EF entity property is "Id":
            // return u.Id;
            //
            // If EF entity property is "UserId":
            // return u.UserId;
            //
            // Replace the line below with whichever matches your entity:
            return u.UserId;     // <-- CHANGE to u.UserId if that's what scaffold produced
        }





    }
}
