using Client.Users.Models;
using Client.Users.Services;

namespace Client
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IUserImporter _userApi;

        public Worker(ILogger<Worker> logger, IUserImporter userApi)
        {
            _logger = logger;
            _userApi = userApi;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Demonstrate CRUD calls once per worker lifetime.
            // (Remove this guard if you want to run it on a timer.)
            try
            {
                var initial = await _userApi.GetUsersAsync(stoppingToken);
                _logger.LogInformation("Initial users: {count}", initial.Count);

                var created = await _userApi.CreateUserAsync(
                    new UserCreateRequest("Client Created", $"client.created.{Guid.NewGuid():N}@example.com"),
                    stoppingToken);

                _logger.LogInformation("Created user {id}", created.Id);

                var fetched = await _userApi.GetUserByIdAsync(created.Id, stoppingToken);
                _logger.LogInformation("Fetched created user exists: {exists}", fetched is not null);

                var updated = await _userApi.UpdateUserAsync(
                    created.Id,
                    new UserUpdateRequest("Client Updated", created.Email),
                    stoppingToken);

                _logger.LogInformation("Updated user success: {success}", updated is not null);

                var deleted = await _userApi.DeleteUserAsync(created.Id, stoppingToken);
                _logger.LogInformation("Deleted user success: {success}", deleted);

                var after = await _userApi.GetUsersAsync(stoppingToken);
                _logger.LogInformation("Users after CRUD: {count}", after.Count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // graceful shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "User API call failed");
            }

            // Keep the worker alive.
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
