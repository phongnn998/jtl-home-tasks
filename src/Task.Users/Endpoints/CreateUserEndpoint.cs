using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Task.Users.Application.Commands;
using Task.Users.Application.Queries;

namespace Task.Users.Endpoints;

public sealed class CreateUserRequest
{
    public string? Username { get; init; }
}

public sealed class CreateUserEndpoint : Endpoint<CreateUserRequest, UserDto>
{
    public override void Configure()
    {
        Post("/users");
        AllowAnonymous();
    }

    public override async System.Threading.Tasks.Task HandleAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await new CreateUserCommand(request.Username)
            .ExecuteAsync(cancellationToken);

        switch (result.Outcome)
        {
            case CreateUserOutcome.Created:
                await Send.ResponseAsync(
                    result.User!,
                    StatusCodes.Status201Created,
                    cancellationToken);
                return;

            case CreateUserOutcome.DuplicateUsername:
                await HttpContext.Response.SendAsync(
                    new { message = "A user with this username already exists." },
                    StatusCodes.Status409Conflict,
                    cancellation: cancellationToken);
                return;

            default:
                await HttpContext.Response.SendAsync(
                    new { message = "Username is required and must be at most 200 characters." },
                    StatusCodes.Status400BadRequest,
                    cancellation: cancellationToken);
                return;
        }
    }
}
