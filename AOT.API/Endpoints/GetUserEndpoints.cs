using System;

namespace AOT.API.Endpoints;

public class GetUserEndpoints
{
    public static IResult Handle(int id)
    {
        return Results.Ok($"User {id}");
    }
}
