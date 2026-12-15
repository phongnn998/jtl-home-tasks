using Task.WorkItems.Application.Queries;

namespace Task.WorkItems.Application;

internal interface IWorkItemReadStore
{
    System.Threading.Tasks.Task<IReadOnlyList<WorkItemDto>> GetByAssigneeAsync(
        Guid assigneeId,
        CancellationToken cancellationToken);
}
