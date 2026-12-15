using Task.Users.Application;
using Task.Users.Domain;
using Task.Users.Infrastructure;
using Xunit;

namespace Task.Tests.Users;

public sealed class InMemoryUserStoreTests
{
    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_rejects_case_insensitive_duplicate()
    {
        var store = new InMemoryUserStore();
        var first = CreateUser("Alex");
        var duplicate = CreateUser("alex");

        var firstOutcome = await store.CreateAsync(first, default);
        var duplicateOutcome = await store.CreateAsync(duplicate, default);

        Assert.Equal(UserCreationOutcome.Created, firstOutcome);
        Assert.Equal(UserCreationOutcome.Duplicate, duplicateOutcome);
        Assert.NotNull(await store.GetAsync(first.Id.Value, default));
        Assert.Null(await store.GetAsync(duplicate.Id.Value, default));
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_allows_only_one_concurrent_duplicate()
    {
        var store = new InMemoryUserStore();

        var outcomes = await System.Threading.Tasks.Task.WhenAll(
            Enumerable.Range(0, 20).Select(index =>
                store.CreateAsync(
                    CreateUser(index % 2 == 0 ? "Concurrent" : "concurrent"),
                    default)));

        Assert.Single(
            outcomes,
            outcome => outcome == UserCreationOutcome.Created);
        Assert.Equal(
            19,
            outcomes.Count(
                outcome => outcome == UserCreationOutcome.Duplicate));
    }

    private static User CreateUser(string username)
    {
        Assert.True(Username.TryCreate(username, out var value));
        return User.Create(value!);
    }
}
