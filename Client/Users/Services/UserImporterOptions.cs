namespace Client.Users.Services;

public sealed class UserImporterOptions
{
    public const string SectionName = "UserImporter";

    public string BaseAddress { get; set; } = "http://localhost:5000";

    // Relative path on the server that returns a JSON array of users.
    public string UsersPath { get; set; } = "/users";
}
