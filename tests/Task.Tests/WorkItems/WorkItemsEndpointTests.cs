using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Task.Users.Application.Queries;
using Task.Users.Endpoints;
using Task.WorkItems.Application.Queries;
using Task.WorkItems.Endpoints;
using Xunit;

namespace Task.Tests.WorkItems;

public sealed class WorkItemsEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WorkItemsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async System.Threading.Tasks.Task Work_item_flow_creates_and_lists()
    {
        var user = await CreateUserAsync();

        var createResponse = await _client.PostAsJsonAsync(
            "/work-items",
            new CreateWorkItemRequest
            {
                Name = "  Prepare release  ",
                AssigneeId = user.Id
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created =
            await createResponse.Content.ReadFromJsonAsync<WorkItemDto>();
        Assert.NotNull(created);
        Assert.Equal("Prepare release", created.Name);
        await AssertJsonPropertiesAsync(
            createResponse,
            "id",
            "name",
            "assigneeId");

        var listResponse = await _client.GetAsync(
            $"/work-items?assigneeId={user.Id}");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var items =
            await listResponse.Content
                .ReadFromJsonAsync<IReadOnlyList<WorkItemDto>>();
        Assert.Contains(items!, item => item == created);

        var listJson = await listResponse.Content.ReadAsStringAsync();
        using var listDocument = JsonDocument.Parse(listJson);
        Assert.All(
            listDocument.RootElement.EnumerateArray(),
            item =>
            {
                var actual = item
                    .EnumerateObject()
                    .Select(property => property.Name)
                    .Order()
                    .ToArray();

                Assert.Equal(
                    new[] { "assigneeId", "id", "name" },
                    actual);
            });
    }

    [Fact]
    public async System.Threading.Tasks.Task Post_returns_not_found_for_unknown_assignee()
    {
        var response = await _client.PostAsJsonAsync(
            "/work-items",
            new CreateWorkItemRequest
            {
                Name = "release",
                AssigneeId = Guid.NewGuid()
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Post_returns_bad_request_for_invalid_input()
    {
        var user = await CreateUserAsync();

        var response = await _client.PostAsJsonAsync(
            "/work-items",
            new CreateWorkItemRequest
            {
                Name = " ",
                AssigneeId = user.Id
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Get_returns_empty_for_no_matches()
    {
        var response = await _client.GetAsync(
            $"/work-items?assigneeId={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items =
            await response.Content
                .ReadFromJsonAsync<IReadOnlyList<WorkItemDto>>();
        Assert.Empty(items!);
    }

    [Fact]
    public async System.Threading.Tasks.Task Get_returns_bad_request_without_assignee()
    {
        var response = await _client.GetAsync("/work-items");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Get_returns_bad_request_for_invalid_assignee()
    {
        var response = await _client.GetAsync(
            "/work-items?assigneeId=not-a-guid");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async System.Threading.Tasks.Task<UserDto> CreateUserAsync()
    {
        var response = await _client.PostAsJsonAsync(
            "/users",
            new CreateUserRequest
            {
                Username = $"work-user-{Guid.NewGuid():N}"
            });

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<UserDto>())!;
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
}
