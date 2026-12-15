using Task.Cqrs;

namespace Task.Users.Application.Queries;

internal sealed class GetUserByIdQueryHandler(
    IUserReadStore readStore)
    : IQueryHandler<GetUserByIdQuery, UserDto?>
{
    public Task<UserDto?> HandleAsync(
        GetUserByIdQuery query,
        CancellationToken cancellationToken)
    {
        return readStore.GetAsync(query.Id, cancellationToken);
    }
}
