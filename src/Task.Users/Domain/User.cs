namespace Task.Users.Domain;

internal sealed class User
{
    private User(UserId id, Username username)
    {
        Id = id;
        Username = username;
    }

    public UserId Id { get; }

    public Username Username { get; }

    public static User Create(Username username)
    {
        return new User(UserId.New(), username);
    }
}
