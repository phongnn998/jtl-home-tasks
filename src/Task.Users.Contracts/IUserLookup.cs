namespace Task.Users.Contracts;

public interface IUserLookup
{
    Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken);
}
