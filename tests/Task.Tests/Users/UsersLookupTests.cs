using Task.Users.Application;
using Task.Users.Application.Queries;
using Task.Users.Infrastructure;
using Xunit;

namespace Task.Tests.Users;

public sealed class UsersLookupTests
{
    [Fact]
    public async System.Threading.Tasks.Task ExistsAsync_returns_true_for_existing_user()
    {
        var user = new UserDto(Guid.NewGuid(), "alex");
        var lookup = new UsersLookup(new StubReadStore(user));

        var exists = await lookup.ExistsAsync(user.Id, default);

        Assert.True(exists);
    }

    [Fact]
    public async System.Threading.Tasks.Task ExistsAsync_returns_false_for_unknown_user()
    {
        var lookup = new UsersLookup(new StubReadStore(null));

        var exists = await lookup.ExistsAsync(Guid.NewGuid(), default);

        Assert.False(exists);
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
