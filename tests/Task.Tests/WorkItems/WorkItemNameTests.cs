using Task.WorkItems.Domain;
using Xunit;

namespace Task.Tests.WorkItems;

public sealed class WorkItemNameTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryCreate_rejects_missing_name(string? value)
    {
        Assert.False(WorkItemName.TryCreate(value, out _));
    }

    [Fact]
    public void TryCreate_trims_name()
    {
        Assert.True(
            WorkItemName.TryCreate("  Prepare release  ", out var name));

        Assert.Equal("Prepare release", name!.Value);
    }

    [Fact]
    public void TryCreate_accepts_200_characters()
    {
        Assert.True(
            WorkItemName.TryCreate(new string('a', 200), out var name));

        Assert.Equal(200, name!.Value.Length);
    }

    [Fact]
    public void TryCreate_rejects_201_characters()
    {
        Assert.False(
            WorkItemName.TryCreate(new string('a', 201), out _));
    }
}
