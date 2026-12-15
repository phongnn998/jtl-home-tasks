using Task.Users.Application;
using Task.Users.Contracts;

namespace Task.Users.Infrastructure;

internal sealed class UsersLookup(IUserReadStore readStore) : IUserLookup
{
    public Task<bool> ExistsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return readStore.ExistsAsync(userId, cancellationToken);
    }
}
