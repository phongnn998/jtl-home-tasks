using Microsoft.Extensions.DependencyInjection;

namespace Task.WorkItems.DependencyInjection;

public static class WorkItemsModule
{
    public static IServiceCollection AddWorkItemsModule(this IServiceCollection services)
    {
        return services;
    }
}
