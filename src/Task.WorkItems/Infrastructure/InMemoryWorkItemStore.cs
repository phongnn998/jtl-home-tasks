using System.Collections.Concurrent;
using Task.WorkItems.Application;
using Task.WorkItems.Application.Queries;
using Task.WorkItems.Domain;

namespace Task.WorkItems.Infrastructure;

internal sealed class InMemoryWorkItemStore
    : IWorkItemWriteRepository,
      IWorkItemReadStore
{
    private readonly ConcurrentDictionary<Guid, WorkItemDto> _workItems = new();

    public System.Threading.Tasks.Task CreateAsync(
        WorkItem workItem,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var dto = new WorkItemDto(
            workItem.Id.Value,
            workItem.Name.Value,
            workItem.AssigneeId);

        if (!_workItems.TryAdd(dto.Id, dto))
        {
            throw new InvalidOperationException(
                $"A work item with ID {dto.Id} already exists.");
        }

        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task<IReadOnlyList<WorkItemDto>>
        GetByAssigneeAsync(
            Guid assigneeId,
            CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<WorkItemDto> result = _workItems.Values
            .Where(workItem => workItem.AssigneeId == assigneeId)
            .OrderBy(workItem => workItem.Id)
            .ToList();

        return System.Threading.Tasks.Task.FromResult(result);
    }
}
