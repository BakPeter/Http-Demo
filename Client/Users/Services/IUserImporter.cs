using Client.Users.Models;

namespace Client.Users.Services;

public interface IUserImporter
{
    Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken);
    Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    Task<UserDto> CreateUserAsync(UserCreateRequest request, CancellationToken cancellationToken);
    Task<UserDto?> UpdateUserAsync(int id, UserUpdateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken);

    // Back-compat for earlier worker code
    Task<IReadOnlyList<UserDto>> ImportUsersAsync(CancellationToken cancellationToken)
        => GetUsersAsync(cancellationToken);
}
