using Mediator.Interfaces;

namespace Mediator.Implementation;

public sealed class Mediator : IMediator
{
    private readonly Dictionary<Type, Func<object, CancellationToken, Task<object>>> _requestHandlers;
    private readonly Dictionary<Type, List<Func<object, CancellationToken, Task>>> _notificationHandlers;

    public Mediator(
        Dictionary<Type, Func<object, CancellationToken, Task<object>>> requestHandlers,
        Dictionary<Type, List<Func<object, CancellationToken, Task>>> notificationHandlers)
    {
        _requestHandlers = requestHandlers;
        _notificationHandlers = notificationHandlers;
    }

    public async Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken ct = default)
    {
        if (!_requestHandlers.TryGetValue(request.GetType(), out var handler))
            throw new InvalidOperationException($"No handler for {request.GetType().Name}");

        var result = await handler(request, ct);
        return (TResponse)result;
    }

    public async Task Publish(
        INotification notification,
        CancellationToken ct = default)
    {
        if (!_notificationHandlers.TryGetValue(notification.GetType(), out var handlers))
            return;

        foreach (var handler in handlers)
        {
            await handler(notification, ct);
        }
    }
}