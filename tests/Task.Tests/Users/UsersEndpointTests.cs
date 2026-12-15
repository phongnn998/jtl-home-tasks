using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Task.Users.Application.Queries;
using Task.Users.Endpoints;
using Xunit;

namespace Task.Tests.Users;

public sealed class UsersEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public UsersEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async System.Threading.Tasks.Task Post_users_creates_and_gets_user()
    {
        var username = $"user-{Guid.NewGuid():N}";
        var createResponse = await _client.PostAsJsonAsync(
            "/users",
            new CreateUserRequest { Username = username });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(created);
        Assert.Equal(username, created.Username);
        await AssertJsonPropertiesAsync(
            createResponse,
            "id",
            "username");

        var getResponse = await _client.GetAsync($"/users/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var found = await getResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(created, found);
        await AssertJsonPropertiesAsync(
            getResponse,
            "id",
            "username");
    }

    private static async System.Threading.Tasks.Task AssertJsonPropertiesAsync(
        HttpResponseMessage response,
        params string[] expectedProperties)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);

        var actual = document.RootElement
            .EnumerateObject()
            .Select(property => property.Name)
            .Order()
            .ToArray();

        Assert.Equal(expectedProperties.Order().ToArray(), actual);
    }

    [Fact]
    public async System.Threading.Tasks.Task Post_users_returns_bad_request_for_invalid_username()
    {
        var response = await _client.PostAsJsonAsync(
            "/users",
            new CreateUserRequest { Username = " " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Post_users_returns_conflict_for_duplicate_case_insensitive_username()
    {
        var username = $"duplicate-{Guid.NewGuid():N}";
        var first = await _client.PostAsJsonAsync(
            "/users",
            new CreateUserRequest { Username = username });
        var duplicate = await _client.PostAsJsonAsync(
            "/users",
            new CreateUserRequest { Username = username.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Get_users_returns_not_found_for_unknown_id()
    {
        var response = await _client.GetAsync($"/users/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Get_users_returns_bad_request_for_invalid_guid()
    {
        var response = await _client.GetAsync("/users/not-a-guid");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
