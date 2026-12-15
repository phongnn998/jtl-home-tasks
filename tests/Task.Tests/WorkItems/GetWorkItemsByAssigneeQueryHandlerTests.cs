using Task.WorkItems.Application;
using Task.WorkItems.Application.Queries;
using Xunit;

namespace Task.Tests.WorkItems;

public sealed class GetWorkItemsByAssigneeQueryHandlerTests
{
    [Fact]
    public async System.Threading.Tasks.Task HandleAsync_returns_read_store_results()
    {
        var assigneeId = Guid.NewGuid();
        IReadOnlyList<WorkItemDto> expected =
        [
            new WorkItemDto(Guid.NewGuid(), "one", assigneeId)
        ];
        var handler = new GetWorkItemsByAssigneeQueryHandler(
            new StubReadStore(expected));

        var result = await handler.HandleAsync(
            new GetWorkItemsByAssigneeQuery(assigneeId),
            default);

        Assert.Same(expected, result);
    }

    [Fact]
    public async System.Threading.Tasks.Task HandleAsync_returns_empty_result()
    {
        IReadOnlyList<WorkItemDto> expected = [];
        var handler = new GetWorkItemsByAssigneeQueryHandler(
            new StubReadStore(expected));

        var result = await handler.HandleAsync(
            new GetWorkItemsByAssigneeQuery(Guid.NewGuid()),
            default);

        Assert.Empty(result);
    }

    private sealed class StubReadStore(IReadOnlyList<WorkItemDto> result)
        : IWorkItemReadStore
    {
        public System.Threading.Tasks.Task<IReadOnlyList<WorkItemDto>>
            GetByAssigneeAsync(
                Guid assigneeId,
                CancellationToken cancellationToken)
        {
            return System.Threading.Tasks.Task.FromResult(result);
        }
    }
}
