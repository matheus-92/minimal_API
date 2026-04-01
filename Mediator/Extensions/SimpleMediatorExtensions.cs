using Mediator.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Extensions;

public static class SimpleMediatorExtensions
{
    public static IServiceCollection AddSimpleMediator(
        this IServiceCollection services,
        Action<MediatorOptions> configure)
    {
        var options = new MediatorOptions();

        configure(options);

        services.AddSingleton<IMediator>(sp =>
        {
            options.Build(sp);

            return new Mediator.Implementation.Mediator(
                options.RequestHandlers,
                options.NotificationHandlers);
        });

            return services;
    }
}