using System.Collections.Concurrent;
using System.Threading;
using Server.Users.Models;

namespace Server.Users.Services;

public sealed class InMemoryUserService : IUserService
{
    private static readonly ConcurrentDictionary<int, UserDto> Store = new(
        new[]
        {
            new KeyValuePair<int, UserDto>(1, new UserDto(1, "Ada Lovelace", "ada@example.com")),
            new KeyValuePair<int, UserDto>(2, new UserDto(2, "Alan Turing", "alan@example.com")),
            new KeyValuePair<int, UserDto>(3, new UserDto(3, "Grace Hopper", "grace@example.com"))
        });

    private static int _nextId = 3;

    public Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyList<UserDto>>(Store.Values.OrderBy(u => u.Id).ToArray());

    public Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
        => Task.FromResult(Store.TryGetValue(id, out var user) ? user : null);

    public Task<UserDto> CreateUserAsync(UserCreateRequest request, CancellationToken cancellationToken)
    {
        var id = Interlocked.Increment(ref _nextId);
        var user = new UserDto(id, request.Name, request.Email);
        Store[id] = user;
        return Task.FromResult(user);
    }

    public Task<UserDto?> UpdateUserAsync(int id, UserUpdateRequest request, CancellationToken cancellationToken)
    {
        while (true)
        {
            if (!Store.TryGetValue(id, out var existing))
            {
                return Task.FromResult<UserDto?>(null);
            }

            var updated = existing with { Name = request.Name, Email = request.Email };

            if (Store.TryUpdate(id, updated, existing))
            {
                return Task.FromResult<UserDto?>(updated);
            }
        }
    }

    public Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken)
        => Task.FromResult(Store.TryRemove(id, out _));
}
