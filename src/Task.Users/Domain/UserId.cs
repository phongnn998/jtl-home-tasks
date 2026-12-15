namespace Task.Users.Domain;

internal readonly record struct UserId(Guid Value)
{
    public static UserId New()
    {
        return new UserId(Guid.NewGuid());
    }
}
