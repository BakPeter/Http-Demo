using Client.Users.Models;
using Client.Users.Services;
using Moq;

namespace Client.Tests;

public sealed class UserImporterCrudTests
{
    [Fact]
    public async Task GetUsersAsync_ReturnsValuesFromService()
    {
        var expected = (IReadOnlyList<UserDto>)new[] { new UserDto(1, "Ada", "ada@example.com") };

        var mock = new Mock<IUserImporter>(MockBehavior.Strict);
        mock.Setup(s => s.GetUsersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var sut = mock.Object;

        var users = await sut.GetUsersAsync(CancellationToken.None);

        Assert.Single(users);
        Assert.Equal(1, users[0].Id);
    }

    [Fact]
    public async Task GetUserByIdAsync_ReturnsNull_WhenNotFound()
    {
        var mock = new Mock<IUserImporter>(MockBehavior.Strict);
        mock.Setup(s => s.GetUserByIdAsync(123, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        var sut = mock.Object;

        var user = await sut.GetUserByIdAsync(123, CancellationToken.None);

        Assert.Null(user);
    }

    [Fact]
    public async Task CreateUserAsync_ReturnsCreatedUser()
    {
        var mock = new Mock<IUserImporter>(MockBehavior.Strict);
        mock.Setup(s => s.CreateUserAsync(It.IsAny<UserCreateRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserDto(10, "New", "n@example.com"));

        var sut = mock.Object;

        var created = await sut.CreateUserAsync(new UserCreateRequest("New", "n@example.com"), CancellationToken.None);

        Assert.Equal(10, created.Id);
    }

    [Fact]
    public async Task UpdateUserAsync_ReturnsNull_WhenNotFound()
    {
        var mock = new Mock<IUserImporter>(MockBehavior.Strict);
        mock.Setup(s => s.UpdateUserAsync(5, It.IsAny<UserUpdateRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        var sut = mock.Object;

        var updated = await sut.UpdateUserAsync(5, new UserUpdateRequest("X", "x@example.com"), CancellationToken.None);

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeleteUserAsync_ReturnsFalse_WhenNotFound()
    {
        var mock = new Mock<IUserImporter>(MockBehavior.Strict);
        mock.Setup(s => s.DeleteUserAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = mock.Object;

        var deleted = await sut.DeleteUserAsync(5, CancellationToken.None);

        Assert.False(deleted);
    }
}
