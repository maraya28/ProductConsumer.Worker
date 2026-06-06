using Azure.Messaging.ServiceBus;
using ProductConsumer.Bus;
using ProductConsumer.Client.Extensions;
using ProductConsumer.Infrastructure.Extensions;
using ProductConsumer.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddWebClients();
builder.Services.AddInfrastructureServices();
builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus"];
    return new ServiceBusClient(connectionString);
});

builder.Services.AddSingleton<ServiceBusPublisher>();

var host = builder.Build();
host.Run();
