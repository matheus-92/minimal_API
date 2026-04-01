using Microsoft.Extensions.DependencyInjection;
using Mediator.Interfaces;

namespace Mediator.Extensions;

public sealed class MediatorOptions
{
    internal Dictionary<Type, Func<object, CancellationToken, Task<object>>> RequestHandlers { get; }
        = new();

    internal Dictionary<Type, List<Func<object, CancellationToken, Task>>> NotificationHandlers { get; }
        = new();

    private IServiceProvider? _serviceProvider;

    internal void Build(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void AddRequestHandler<TRequest, TResponse>()
        where TRequest : IRequest<TResponse>
    {
        RequestHandlers[typeof(TRequest)] =
            async (object request, CancellationToken ct) =>
            {
                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider
                    .GetRequiredService<IRequestHandler<TRequest, TResponse>>();

                var result = handler.Handle((TRequest)request);

                return (object)result;
            };
    }

    public void AddNotificationHandler<TNotification>()
        where TNotification : INotification
    {
        if (!NotificationHandlers.TryGetValue(typeof(TNotification), out var handlers))
        {
            handlers = new List<Func<object, CancellationToken, Task>>();
            NotificationHandlers[typeof(TNotification)] = handlers;
        }

        handlers.Add(
            async (object notification, CancellationToken ct) =>
            {
                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider
                    .GetRequiredService<INotificationHandler<TNotification>>();

                handler.Handle((TNotification)notification);

                await Task.CompletedTask;
            });
    }
}