using AOT.API.Endpoints;
using AOT.API.Serialization;
using AOT.SERVICES.User.NotificationHandlers;
using AOT.SERVICES.User.Notifications;
using AOT.SERVICES.User.RequestHandlers;
using AOT.SERVICES.User.Requests;
using Mediator.Extensions;
using Mediator.Interfaces;

public sealed class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        IServiceCollection services = builder.Services;

        services.AddScoped<IRequestHandler<UserRequest, string>, UserRequestsHandlers>();
        services.AddScoped<INotificationHandler<UserNotification>, UserNotificationHandlers>();
        
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.TypeInfoResolver = AppJsonContext.Default;
        });
        
        services.AddSimpleMediator(options =>
        {
            options.AddRequestHandler<UserRequest, string>();

            options.AddNotificationHandler<UserNotification>();
        });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        var app = builder.Build();


        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.MapUserEndpoint();

        app.Run();
    }
}
