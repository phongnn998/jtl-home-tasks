using Task.Cqrs;

namespace Task.WorkItems.Application.Queries;

internal sealed class GetWorkItemsByAssigneeQueryHandler(
    IWorkItemReadStore readStore)
    : IQueryHandler<
        GetWorkItemsByAssigneeQuery,
        IReadOnlyList<WorkItemDto>>
{
    public System.Threading.Tasks.Task<IReadOnlyList<WorkItemDto>> HandleAsync(
        GetWorkItemsByAssigneeQuery query,
        CancellationToken cancellationToken)
    {
        return readStore.GetByAssigneeAsync(
            query.AssigneeId,
            cancellationToken);
    }
}
