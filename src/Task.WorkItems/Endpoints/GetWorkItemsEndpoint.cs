using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Task.Cqrs;
using Task.WorkItems.Application.Queries;

namespace Task.WorkItems.Endpoints;

public sealed class GetWorkItemsRequest
{
    public Guid AssigneeId { get; init; }
}

public sealed class GetWorkItemsEndpoint(
    IQueryHandler<
        GetWorkItemsByAssigneeQuery,
        IReadOnlyList<WorkItemDto>> queryHandler)
    : Endpoint<GetWorkItemsRequest, IReadOnlyList<WorkItemDto>>
{
    public override void Configure()
    {
        Get("/work-items");
        AllowAnonymous();
    }

    public override async System.Threading.Tasks.Task HandleAsync(
        GetWorkItemsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.AssigneeId == Guid.Empty)
        {
            await Send.ErrorsAsync(
                StatusCodes.Status400BadRequest,
                cancellationToken);
            return;
        }

        var workItems = await queryHandler.HandleAsync(
            new GetWorkItemsByAssigneeQuery(request.AssigneeId),
            cancellationToken);

        await Send.OkAsync(workItems, cancellationToken);
    }
}
