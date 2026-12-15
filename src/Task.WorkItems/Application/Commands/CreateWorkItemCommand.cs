using FastEndpoints;

namespace Task.WorkItems.Application.Commands;

internal sealed record CreateWorkItemCommand(
    string? Name,
    Guid AssigneeId)
    : ICommand<CreateWorkItemResult>;
