using Task.Users.Application;
using Task.Users.Application.Queries;
using Xunit;

namespace Task.Tests.Users;

public sealed class GetUserByIdQueryHandlerTests
{
    [Fact]
    public async System.Threading.Tasks.Task HandleAsync_returns_dto_from_read_store()
    {
        var expected = new UserDto(Guid.NewGuid(), "alex");
        var handler = new GetUserByIdQueryHandler(
            new StubReadStore(expected));

        var result = await handler.HandleAsync(
            new GetUserByIdQuery(expected.Id),
            default);

        Assert.Same(expected, result);
    }

    [Fact]
    public async System.Threading.Tasks.Task HandleAsync_returns_null_when_user_does_not_exist()
    {
        var handler = new GetUserByIdQueryHandler(new StubReadStore(null));

        var result = await handler.HandleAsync(
            new GetUserByIdQuery(Guid.NewGuid()),
            default);

        Assert.Null(result);
    }

    private sealed class StubReadStore(UserDto? result) : IUserReadStore
    {
        public System.Threading.Tasks.Task<UserDto?> GetAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return System.Threading.Tasks.Task.FromResult(result);
        }

        public System.Threading.Tasks.Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return System.Threading.Tasks.Task.FromResult(result?.Id == id);
        }
    }
}
