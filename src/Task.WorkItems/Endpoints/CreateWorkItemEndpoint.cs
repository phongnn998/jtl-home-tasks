using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Task.WorkItems.Application.Commands;
using Task.WorkItems.Application.Queries;

namespace Task.WorkItems.Endpoints;

public sealed class CreateWorkItemRequest
{
    public string? Name { get; init; }

    public Guid AssigneeId { get; init; }
}

public sealed class CreateWorkItemEndpoint
    : Endpoint<CreateWorkItemRequest, WorkItemDto>
{
    public override void Configure()
    {
        Post("/work-items");
        AllowAnonymous();
    }

    public override async System.Threading.Tasks.Task HandleAsync(
        CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await new CreateWorkItemCommand(
                request.Name,
                request.AssigneeId)
            .ExecuteAsync(cancellationToken);

        switch (result.Outcome)
        {
            case CreateWorkItemOutcome.Created:
                await Send.ResponseAsync(
                    result.WorkItem!,
                    StatusCodes.Status201Created,
                    cancellationToken);
                return;

            case CreateWorkItemOutcome.AssigneeNotFound:
                await Send.NotFoundAsync(cancellationToken);
                return;

            default:
                await HttpContext.Response.SendAsync(
                    new { message = "Name is required and must be at most 200 characters; assigneeId must be valid." },
                    StatusCodes.Status400BadRequest,
                    cancellation: cancellationToken);
                return;
        }
    }
}
