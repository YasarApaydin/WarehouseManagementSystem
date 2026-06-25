using FluentValidation;
using Manager.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Manager.DependencyInjection;
public static class ManagerServiceRegistration
{
    public static IServiceCollection AddManager(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ManagerServiceRegistration).Assembly);

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(ManagerServiceRegistration).Assembly);

        return services;
    }
}