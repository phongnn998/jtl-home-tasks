namespace Task.WorkItems.Domain;

internal sealed class WorkItem
{
    private WorkItem(WorkItemId id, WorkItemName name, Guid assigneeId)
    {
        Id = id;
        Name = name;
        AssigneeId = assigneeId;
    }

    public WorkItemId Id { get; }

    public WorkItemName Name { get; }

    public Guid AssigneeId { get; }

    public static WorkItem Create(WorkItemName name, Guid assigneeId)
    {
        return new WorkItem(WorkItemId.New(), name, assigneeId);
    }
}
