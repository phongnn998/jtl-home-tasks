using Task.WorkItems.Domain;
using Task.WorkItems.Infrastructure;
using Xunit;

namespace Task.Tests.WorkItems;

public sealed class InMemoryWorkItemStoreTests
{
    [Fact]
    public async System.Threading.Tasks.Task GetByAssigneeAsync_filters_items()
    {
        var store = new InMemoryWorkItemStore();
        var assigneeId = Guid.NewGuid();
        var otherAssigneeId = Guid.NewGuid();

        await store.CreateAsync(CreateItem("one", assigneeId), default);
        await store.CreateAsync(CreateItem("two", assigneeId), default);
        await store.CreateAsync(CreateItem("other", otherAssigneeId), default);

        var result = await store.GetByAssigneeAsync(assigneeId, default);

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal(assigneeId, item.AssigneeId));
    }

    [Fact]
    public async System.Threading.Tasks.Task GetByAssigneeAsync_returns_empty_for_no_matches()
    {
        var store = new InMemoryWorkItemStore();
        await store.CreateAsync(
            CreateItem("one", Guid.NewGuid()),
            default);

        var result = await store.GetByAssigneeAsync(Guid.NewGuid(), default);

        Assert.Empty(result);
    }

    private static WorkItem CreateItem(string name, Guid assigneeId)
    {
        Assert.True(WorkItemName.TryCreate(name, out var value));
        return WorkItem.Create(value!, assigneeId);
    }
}
