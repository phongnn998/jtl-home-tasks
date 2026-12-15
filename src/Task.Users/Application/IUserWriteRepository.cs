using Task.Users.Domain;

namespace Task.Users.Application;

internal interface IUserWriteRepository
{
    Task<UserCreationOutcome> CreateAsync(
        User user,
        CancellationToken cancellationToken);
}

internal enum UserCreationOutcome
{
    Created,
    Duplicate
}
