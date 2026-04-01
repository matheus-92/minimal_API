using Mediator.Interfaces;

namespace AOT.SERVICES.User.Requests;

public sealed class UserRequest : IRequest<string>
{
    public string Name { get; set; } = string.Empty;
}
