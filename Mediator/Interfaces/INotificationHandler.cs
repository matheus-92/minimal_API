namespace Mediator.Interfaces;

public interface INotificationHandler<TNotification> 
    where TNotification : INotification
{
    public void Handle(TNotification notification);
}
