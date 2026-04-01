using System;

namespace AOT.API.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoint(this IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("/User");

        group.MapGet("/", CreateUserEndpoints.HandleAsync);

        return endpoint;
    }
}
