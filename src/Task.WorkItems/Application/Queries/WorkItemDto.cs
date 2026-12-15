namespace Task.WorkItems.Application.Queries;

public sealed record WorkItemDto(
    Guid Id,
    string Name,
    Guid AssigneeId);
