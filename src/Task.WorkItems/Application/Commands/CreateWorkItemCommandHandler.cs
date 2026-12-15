using FastEndpoints;
using Task.Users.Contracts;
using Task.WorkItems.Application.Queries;
using Task.WorkItems.Domain;

namespace Task.WorkItems.Application.Commands;

internal sealed class CreateWorkItemCommandHandler(
    IUserLookup userLookup,
    IWorkItemWriteRepository repository)
    : ICommandHandler<CreateWorkItemCommand, CreateWorkItemResult>
{
    public async System.Threading.Tasks.Task<CreateWorkItemResult> ExecuteAsync(
        CreateWorkItemCommand command,
        CancellationToken cancellationToken)
    {
        if (command.AssigneeId == Guid.Empty ||
            !WorkItemName.TryCreate(command.Name, out var name))
        {
            return new CreateWorkItemResult(
                CreateWorkItemOutcome.InvalidInput);
        }

        var assigneeExists = await userLookup.ExistsAsync(
            command.AssigneeId,
            cancellationToken);

        if (!assigneeExists)
        {
            return new CreateWorkItemResult(
                CreateWorkItemOutcome.AssigneeNotFound);
        }

        var workItem = WorkItem.Create(name!, command.AssigneeId);
        await repository.CreateAsync(workItem, cancellationToken);

        return new CreateWorkItemResult(
            CreateWorkItemOutcome.Created,
            new WorkItemDto(
                workItem.Id.Value,
                workItem.Name.Value,
                workItem.AssigneeId));
    }
}
