namespace Task.WorkItems.Domain;

internal readonly record struct WorkItemId(Guid Value)
{
    public static WorkItemId New()
    {
        return new WorkItemId(Guid.NewGuid());
    }
}
