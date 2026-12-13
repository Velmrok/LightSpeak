using Common.Constants;
using Common.Dto;
using Common.Dto.Events;
using JasperFx.CodeGeneration.Model;
using JasperFx.Core;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.RabbitMQ;

namespace ServersService.src;

public static class WolverineConfiguration
{
    public static void AddAndConfigureWolverine(this WebApplicationBuilder builder)
    {
        builder.UseWolverine(opts =>
        {
            opts.ServiceLocationPolicy = ServiceLocationPolicy.AllowedButWarn;
            var rabbit = opts.UseRabbitMq(builder.Configuration.GetConnectionString("rabbitmq")!)
                .AutoProvision()
                .BindExchange("amq.topic", ex =>
                {
                    ex.ExchangeType = ExchangeType.Topic;
                });
            rabbit.ToQueue("servers-service.user.data-change", UserDataChangedEvent.RoutingKey);
            rabbit.ToQueue("servers-service.dev.seed", DevSeedUsersCreatedEvent.RoutingKey);
            rabbit.ToQueue("servers-service.user.deleted", UserDeletedEvent.RoutingKey);

            opts.ApplicationAssembly = typeof(UserDataChangeHandler).Assembly;

            opts.ListenToRabbitQueue("servers-service.user.data-change")
            .DefaultIncomingMessage<UserDataChangedEvent>();

            opts.ListenToRabbitQueue("servers-service.dev.seed")
            .DefaultIncomingMessage<DevSeedUsersCreatedEvent>();

            opts.ListenToRabbitQueue("servers-service.user.deleted")
            .DefaultIncomingMessage<UserDeletedEvent>();

            opts.OnException<Exception>()
                .RetryWithCooldown(1.Seconds(), 5.Seconds(), 15.Seconds())
                .Then.MoveToErrorQueue();
            opts.UseSystemTextJsonForSerialization(o =>
            {
                o.PropertyNameCaseInsensitive = true;
            });
        });
    }
}