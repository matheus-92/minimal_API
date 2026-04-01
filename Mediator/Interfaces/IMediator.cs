using System;

namespace Mediator.Interfaces;

public interface IMediator
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request,CancellationToken ct = default);
    public Task Publish(INotification notification,CancellationToken ct = default);
}
