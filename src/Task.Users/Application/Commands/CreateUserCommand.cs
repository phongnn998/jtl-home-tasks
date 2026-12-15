using FastEndpoints;

namespace Task.Users.Application.Commands;

internal sealed record CreateUserCommand(string? Username)
    : ICommand<CreateUserResult>;
