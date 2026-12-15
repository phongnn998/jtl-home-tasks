using FastEndpoints;
using Task.Cqrs;
using Task.Users.Application.Queries;

namespace Task.Users.Endpoints;

public sealed class GetUserRequest
{
    public Guid Id { get; init; }
}

public sealed class GetUserEndpoint(
    IQueryHandler<GetUserByIdQuery, UserDto?> queryHandler)
    : Endpoint<GetUserRequest, UserDto>
{
    public override void Configure()
    {
        Get("/users/{Id}");
        AllowAnonymous();
    }

    public override async System.Threading.Tasks.Task HandleAsync(
        GetUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await queryHandler.HandleAsync(
            new GetUserByIdQuery(request.Id),
            cancellationToken);

        if (user is null)
        {
            await Send.NotFoundAsync(cancellationToken);
            return;
        }

        await Send.OkAsync(user, cancellationToken);
    }
}
