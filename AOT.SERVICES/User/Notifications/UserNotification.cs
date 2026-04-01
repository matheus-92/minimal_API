using System;
using Mediator.Interfaces;

namespace AOT.SERVICES.User.Notifications;

public class UserNotification :INotification
{
    public string Name {get;set;} = string.Empty;
}
