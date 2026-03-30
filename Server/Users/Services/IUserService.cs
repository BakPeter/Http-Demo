using Server.Users.Models;

namespace Server.Users.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken);
    Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    Task<UserDto> CreateUserAsync(UserCreateRequest request, CancellationToken cancellationToken);
    Task<UserDto?> UpdateUserAsync(int id, UserUpdateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken);
}
