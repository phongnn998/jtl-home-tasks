namespace Task.WorkItems.Domain;

internal sealed class WorkItemName
{
    private const int MaximumLength = 200;

    private WorkItemName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static bool TryCreate(string? value, out WorkItemName? name)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > MaximumLength)
        {
            name = null;
            return false;
        }

        name = new WorkItemName(trimmed);
        return true;
    }
}
