using Task.Users.Domain;
using Xunit;

namespace Task.Tests.Users;

public sealed class UsernameTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryCreate_rejects_missing_username(string? value)
    {
        Assert.False(Username.TryCreate(value, out _));
    }

    [Fact]
    public void TryCreate_trims_username()
    {
        Assert.True(Username.TryCreate("  alex  ", out var username));
        Assert.Equal("alex", username!.Value);
    }

    [Fact]
    public void TryCreate_accepts_200_characters()
    {
        Assert.True(
            Username.TryCreate(new string('a', 200), out var username));

        Assert.Equal(200, username!.Value.Length);
    }

    [Fact]
    public void TryCreate_rejects_201_characters()
    {
        Assert.False(Username.TryCreate(new string('a', 201), out _));
    }

    [Theory]
    [InlineData("alex@example.com")]
    [InlineData("José")]
    [InlineData("user name-1")]
    public void TryCreate_does_not_restrict_character_set(string value)
    {
        Assert.True(Username.TryCreate(value, out var username));
        Assert.Equal(value, username!.Value);
    }
}
