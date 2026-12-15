using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Task.Users.Application.Queries;
using Task.Users.Endpoints;
using Xunit;

namespace Task.Tests.Integration;

public sealed class TestStateIsolationTests
{
    [Fact]
    public async System.Threading.Tasks.Task Separate_hosts_do_not_share_user_state()
    {
        await using var firstHost = new WebApplicationFactory<Program>();
        await using var secondHost = new WebApplicationFactory<Program>();

        using var firstClient = firstHost.CreateClient();
        using var secondClient = secondHost.CreateClient();

        var createResponse = await firstClient.PostAsJsonAsync(
            "/users",
            new CreateUserRequest
            {
                Username = $"isolated-{Guid.NewGuid():N}"
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created =
            await createResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(created);

        var isolatedResponse = await secondClient.GetAsync(
            $"/users/{created.Id}");

        Assert.Equal(HttpStatusCode.NotFound, isolatedResponse.StatusCode);
    }
}
