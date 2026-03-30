using Microsoft.AspNetCore.Mvc;
using Moq;
using Server.Controllers;
using Server.Users.Models;
using Server.Users.Services;

namespace Server.Tests;

public sealed class InMemoryUserServiceTests
{
    [Fact]
    public async Task GetUsersAsync_ReturnsSeededUsers()
    {
        var sut = new InMemoryUserService();

        var users = await sut.GetUsersAsync(CancellationToken.None);

        Assert.True(users.Count >= 3);
        Assert.Equal(users.OrderBy(u => u.Id).Select(u => u.Id), users.Select(u => u.Id));
    }

    [Fact]
    public async Task CreateThenGetById_ReturnsCreatedUser()
    {
        var sut = new InMemoryUserService();

        var created = await sut.CreateUserAsync(new UserCreateRequest("X", "x@example.com"), CancellationToken.None);
        var fetched = await sut.GetUserByIdAsync(created.Id, CancellationToken.None);

        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched!.Id);
        Assert.Equal("X", fetched.Name);
    }

    [Fact]
    public async Task UpdateUserAsync_WhenMissing_ReturnsNull()
    {
        var sut = new InMemoryUserService();

        var updated = await sut.UpdateUserAsync(-1, new UserUpdateRequest("Y", "y@example.com"), CancellationToken.None);

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeleteUserAsync_WhenMissing_ReturnsFalse()
    {
        var sut = new InMemoryUserService();

        var deleted = await sut.DeleteUserAsync(-1, CancellationToken.None);

        Assert.False(deleted);
    }
}

public sealed class UsersControllerTests
{
    [Fact]
    public async Task GetUsers_ReturnsOkWithUsers()
    {
        var mock = new Mock<IUserService>(MockBehavior.Strict);
        mock.Setup(s => s.GetUsersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<UserDto>)new[] { new UserDto(1, "Ada", "ada@example.com") });

        var controller = new UsersController(mock.Object);

        var result = await controller.GetUsers(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var users = Assert.IsAssignableFrom<IReadOnlyList<UserDto>>(ok.Value);
        Assert.Single(users);
    }

    [Fact]
    public async Task GetUserById_WhenMissing_ReturnsNotFound()
    {
        var mock = new Mock<IUserService>(MockBehavior.Strict);
        mock.Setup(s => s.GetUserByIdAsync(123, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        var controller = new UsersController(mock.Object);

        var result = await controller.GetUserById(123, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var mock = new Mock<IUserService>(MockBehavior.Strict);
        mock.Setup(s => s.CreateUserAsync(It.IsAny<UserCreateRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserDto(10, "New", "n@example.com"));

        var controller = new UsersController(mock.Object);

        var result = await controller.Create(new UserCreateRequest("New", "n@example.com"), CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(UsersController.GetUserById), created.ActionName);
        var value = Assert.IsType<UserDto>(created.Value);
        Assert.Equal(10, value.Id);
    }

    [Fact]
    public async Task Update_WhenMissing_ReturnsNotFound()
    {
        var mock = new Mock<IUserService>(MockBehavior.Strict);
        mock.Setup(s => s.UpdateUserAsync(5, It.IsAny<UserUpdateRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);

        var controller = new UsersController(mock.Object);

        var result = await controller.Update(5, new UserUpdateRequest("X", "x@example.com"), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_WhenMissing_ReturnsNotFound()
    {
        var mock = new Mock<IUserService>(MockBehavior.Strict);
        mock.Setup(s => s.DeleteUserAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var controller = new UsersController(mock.Object);

        var result = await controller.Delete(5, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
