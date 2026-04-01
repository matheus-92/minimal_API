using System;
using AOT.SERVICES.User.Notifications;
using AOT.SERVICES.User.Requests;
using Mediator.Interfaces;

namespace AOT.API.Endpoints;

public static class CreateUserEndpoints
{
    public static async Task<IResult> HandleAsync(
        IMediator mediator)
    {
        var result = await mediator.Send(new UserRequest
        {
            Name = "Naruto"
        });

        await mediator.Publish(new UserNotification
        {
            Name = "Sukuna"
        });

        return Results.Ok(result);
    }
}
