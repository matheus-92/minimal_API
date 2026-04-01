using AOT.SERVICES.User.Requests;
using Mediator.Interfaces;

namespace AOT.SERVICES.User.RequestHandlers;

public sealed class UserRequestsHandlers : IRequestHandler<UserRequest, string>
{
    public string Handle(UserRequest request)
    {
        return $"This is the Request for ${request.Name}";
    }
}
