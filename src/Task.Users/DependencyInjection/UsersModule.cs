using Microsoft.Extensions.DependencyInjection;
using Task.Cqrs;
using Task.Users.Application;
using Task.Users.Application.Queries;
using Task.Users.Contracts;
using Task.Users.Infrastructure;

namespace Task.Users.DependencyInjection;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryUserStore>();
        services.AddSingleton<IUserWriteRepository>(
            provider => provider.GetRequiredService<InMemoryUserStore>());
        services.AddSingleton<IUserReadStore>(
            provider => provider.GetRequiredService<InMemoryUserStore>());
        services.AddScoped<IUserLookup, UsersLookup>();
        services.AddScoped<
            IQueryHandler<GetUserByIdQuery, UserDto?>,
            GetUserByIdQueryHandler>();

        return services;
    }
}
