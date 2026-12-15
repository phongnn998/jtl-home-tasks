using System.Collections.Concurrent;
using Task.Users.Application;
using Task.Users.Application.Queries;
using Task.Users.Domain;

namespace Task.Users.Infrastructure;

internal sealed class InMemoryUserStore
    : IUserWriteRepository,
      IUserReadStore
{
    private readonly ConcurrentDictionary<Guid, UserDto> _users = new();
    private readonly ConcurrentDictionary<string, Guid> _usernameIndex =
        new(StringComparer.OrdinalIgnoreCase);

    public Task<UserCreationOutcome> CreateAsync(
        User user,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var id = user.Id.Value;
        if (!_usernameIndex.TryAdd(user.Username.Value, id))
        {
            return System.Threading.Tasks.Task.FromResult(
                UserCreationOutcome.Duplicate);
        }

        if (_users.TryAdd(id, new UserDto(id, user.Username.Value)))
        {
            return System.Threading.Tasks.Task.FromResult(
                UserCreationOutcome.Created);
        }

        _usernameIndex.TryRemove(
            new KeyValuePair<string, Guid>(user.Username.Value, id));

        return System.Threading.Tasks.Task.FromResult(
            UserCreationOutcome.Duplicate);
    }

    public Task<UserDto?> GetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return System.Threading.Tasks.Task.FromResult(
            _users.TryGetValue(id, out var user) ? user : null);
    }

    public Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return System.Threading.Tasks.Task.FromResult(_users.ContainsKey(id));
    }
}
