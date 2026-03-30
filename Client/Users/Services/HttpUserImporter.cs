using System.Net;
using System.Net.Http.Json;
using Client.Users.Models;
using Microsoft.Extensions.Options;

namespace Client.Users.Services;

public sealed class HttpUserImporter(HttpClient httpClient, IOptions<UserImporterOptions> options) : IUserImporter
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly UserImporterOptions _options = options.Value;

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _httpClient.GetFromJsonAsync<List<UserDto>>(
                _options.UsersPath,
                cancellationToken)
            .ConfigureAwait(false);

        return users ?? [];
    }

    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"{_options.UsersPath}/{id}", cancellationToken)
            .ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<UserDto> CreateUserAsync(UserCreateRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(_options.UsersPath, request, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken)
            .ConfigureAwait(false);

        return created ?? throw new InvalidOperationException("Server returned empty response for create user.");
    }

    public async Task<UserDto?> UpdateUserAsync(int id, UserUpdateRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync($"{_options.UsersPath}/{id}", request, cancellationToken)
            .ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"{_options.UsersPath}/{id}", cancellationToken)
            .ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public Task<IReadOnlyList<UserDto>> ImportUsersAsync(CancellationToken cancellationToken)
        => GetUsersAsync(cancellationToken);
}
