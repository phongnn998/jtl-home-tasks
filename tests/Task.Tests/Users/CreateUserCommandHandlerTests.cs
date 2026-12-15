using Task.Users.Application.Commands;
using Task.Users.Infrastructure;
using Xunit;

namespace Task.Tests.Users;

public sealed class CreateUserCommandHandlerTests
{
    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_creates_user()
    {
        var handler = new CreateUserCommandHandler(new InMemoryUserStore());

        var result = await handler.ExecuteAsync(
            new CreateUserCommand("  alex  "),
            default);

        Assert.Equal(CreateUserOutcome.Created, result.Outcome);
        Assert.Equal("alex", result.User!.Username);
    }

    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_returns_invalid_username()
    {
        var handler = new CreateUserCommandHandler(new InMemoryUserStore());

        var result = await handler.ExecuteAsync(
            new CreateUserCommand(" "),
            default);

        Assert.Equal(CreateUserOutcome.InvalidUsername, result.Outcome);
        Assert.Null(result.User);
    }

    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_returns_duplicate_username()
    {
        var store = new InMemoryUserStore();
        var handler = new CreateUserCommandHandler(store);

        await handler.ExecuteAsync(new CreateUserCommand("Alex"), default);
        var result = await handler.ExecuteAsync(
            new CreateUserCommand("alex"),
            default);

        Assert.Equal(CreateUserOutcome.DuplicateUsername, result.Outcome);
    }
}
