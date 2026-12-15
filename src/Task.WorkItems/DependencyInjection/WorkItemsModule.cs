using Microsoft.Extensions.DependencyInjection;
using Task.Cqrs;
using Task.WorkItems.Application;
using Task.WorkItems.Application.Queries;
using Task.WorkItems.Infrastructure;

namespace Task.WorkItems.DependencyInjection;

public static class WorkItemsModule
{
    public static IServiceCollection AddWorkItemsModule(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryWorkItemStore>();
        services.AddSingleton<IWorkItemWriteRepository>(
            provider => provider.GetRequiredService<InMemoryWorkItemStore>());
        services.AddSingleton<IWorkItemReadStore>(
            provider => provider.GetRequiredService<InMemoryWorkItemStore>());
        services.AddScoped<
            IQueryHandler<
                GetWorkItemsByAssigneeQuery,
                IReadOnlyList<WorkItemDto>>,
            GetWorkItemsByAssigneeQueryHandler>();

        return services;
    }
}
