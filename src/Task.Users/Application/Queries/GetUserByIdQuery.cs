using Task.Cqrs;

namespace Task.Users.Application.Queries;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserDto?>;
