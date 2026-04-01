using System;
using AOT.SERVICES.User.Notifications;
using Mediator.Interfaces;

namespace AOT.SERVICES.User.NotificationHandlers;

public class UserNotificationHandlers : INotificationHandler<UserNotification>
{
    public void Handle(UserNotification notification)
    {
        Console.WriteLine($"This is the notification for {notification.Name}");
    }
}
