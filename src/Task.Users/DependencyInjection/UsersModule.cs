using Microsoft.Extensions.DependencyInjection;

namespace Task.Users.DependencyInjection;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        return services;
    }
}
