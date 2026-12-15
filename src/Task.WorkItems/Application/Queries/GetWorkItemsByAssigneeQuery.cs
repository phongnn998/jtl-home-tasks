using Task.Cqrs;

namespace Task.WorkItems.Application.Queries;

public sealed record GetWorkItemsByAssigneeQuery(Guid AssigneeId)
    : IQuery<IReadOnlyList<WorkItemDto>>;
