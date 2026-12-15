using Task.Users.Contracts;
using Task.WorkItems.Application;
using Task.WorkItems.Application.Commands;
using Task.WorkItems.Application.Queries;
using Task.WorkItems.Domain;
using Task.WorkItems.Infrastructure;
using Xunit;

namespace Task.Tests.WorkItems;

public sealed class CreateWorkItemCommandHandlerTests
{
    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_creates_for_existing_assignee()
    {
        var assigneeId = Guid.NewGuid();
        var store = new InMemoryWorkItemStore();
        var handler = new CreateWorkItemCommandHandler(
            new StubUserLookup(true),
            store);

        var result = await handler.ExecuteAsync(
            new CreateWorkItemCommand("  release  ", assigneeId),
            default);

        Assert.Equal(CreateWorkItemOutcome.Created, result.Outcome);
        Assert.Equal("release", result.WorkItem!.Name);
        Assert.Equal(assigneeId, result.WorkItem.AssigneeId);
        Assert.Single(
            await store.GetByAssigneeAsync(assigneeId, default));
    }

    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_returns_not_found_for_unknown_assignee()
    {
        var store = new CountingRepository();
        var handler = new CreateWorkItemCommandHandler(
            new StubUserLookup(false),
            store);

        var result = await handler.ExecuteAsync(
            new CreateWorkItemCommand("release", Guid.NewGuid()),
            default);

        Assert.Equal(CreateWorkItemOutcome.AssigneeNotFound, result.Outcome);
        Assert.Equal(0, store.CreateCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async System.Threading.Tasks.Task ExecuteAsync_rejects_invalid_name(string? name)
    {
        var lookup = new StubUserLookup(true);
        var handler = new CreateWorkItemCommandHandler(
            lookup,
            new CountingRepository());

        var result = await handler.ExecuteAsync(
            new CreateWorkItemCommand(name, Guid.NewGuid()),
            default);

        Assert.Equal(CreateWorkItemOutcome.InvalidInput, result.Outcome);
        Assert.Equal(0, lookup.CallCount);
    }

    [Fact]
    public async System.Threading.Tasks.Task ExecuteAsync_rejects_empty_assignee_id()
    {
        var lookup = new StubUserLookup(true);
        var handler = new CreateWorkItemCommandHandler(
            lookup,
            new CountingRepository());

        var result = await handler.ExecuteAsync(
            new CreateWorkItemCommand("release", Guid.Empty),
            default);

        Assert.Equal(CreateWorkItemOutcome.InvalidInput, result.Outcome);
        Assert.Equal(0, lookup.CallCount);
    }

    private sealed class StubUserLookup(bool exists) : IUserLookup
    {
        public int CallCount { get; private set; }

        public System.Threading.Tasks.Task<bool> ExistsAsync(
            Guid userId,
            CancellationToken cancellationToken)
        {
            CallCount++;
            return System.Threading.Tasks.Task.FromResult(exists);
        }
    }

    private sealed class CountingRepository : IWorkItemWriteRepository
    {
        public int CreateCount { get; private set; }

        public System.Threading.Tasks.Task CreateAsync(
            WorkItem workItem,
            CancellationToken cancellationToken)
        {
            CreateCount++;
            return System.Threading.Tasks.Task.CompletedTask;
        }
    }
}
