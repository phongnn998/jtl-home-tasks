using Task.Users.Application.Queries;

namespace Task.Users.Application.Commands;

internal sealed record CreateUserResult(
    CreateUserOutcome Outcome,
    UserDto? User = null);

internal enum CreateUserOutcome
{
    Created,
    InvalidUsername,
    DuplicateUsername
}
