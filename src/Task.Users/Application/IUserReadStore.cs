using Task.Users.Application.Queries;

namespace Task.Users.Application;

internal interface IUserReadStore
{
    Task<UserDto?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
