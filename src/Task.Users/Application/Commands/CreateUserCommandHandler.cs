using FastEndpoints;
using Task.Users.Application.Queries;
using Task.Users.Domain;

namespace Task.Users.Application.Commands;

internal sealed class CreateUserCommandHandler(
    IUserWriteRepository repository)
    : ICommandHandler<CreateUserCommand, CreateUserResult>
{
    public async Task<CreateUserResult> ExecuteAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        if (!Username.TryCreate(command.Username, out var username))
        {
            return new CreateUserResult(CreateUserOutcome.InvalidUsername);
        }

        var user = User.Create(username!);
        var outcome = await repository.CreateAsync(user, cancellationToken);

        return outcome == UserCreationOutcome.Duplicate
            ? new CreateUserResult(CreateUserOutcome.DuplicateUsername)
            : new CreateUserResult(
                CreateUserOutcome.Created,
                new UserDto(user.Id.Value, user.Username.Value));
    }
}
