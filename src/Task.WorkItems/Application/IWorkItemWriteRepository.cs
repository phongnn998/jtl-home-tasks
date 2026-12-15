using Task.WorkItems.Domain;

namespace Task.WorkItems.Application;

internal interface IWorkItemWriteRepository
{
    System.Threading.Tasks.Task CreateAsync(
        WorkItem workItem,
        CancellationToken cancellationToken);
}
