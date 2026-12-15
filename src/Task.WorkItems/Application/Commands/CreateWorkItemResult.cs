using Task.WorkItems.Application.Queries;

namespace Task.WorkItems.Application.Commands;

internal sealed record CreateWorkItemResult(
    CreateWorkItemOutcome Outcome,
    WorkItemDto? WorkItem = null);

internal enum CreateWorkItemOutcome
{
    Created,
    InvalidInput,
    AssigneeNotFound
}
