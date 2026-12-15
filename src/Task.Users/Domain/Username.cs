namespace Task.Users.Domain;

internal sealed class Username
{
    private const int MaximumLength = 200;

    private Username(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static bool TryCreate(string? value, out Username? username)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > MaximumLength)
        {
            username = null;
            return false;
        }

        username = new Username(trimmed);
        return true;
    }
}
