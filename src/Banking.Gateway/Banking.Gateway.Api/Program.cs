using Banking.Gateway.Api.Api.Endpoints;
using Banking.Gateway.Api.Application.External.ServiceBusSender;
using Banking.Gateway.Api.Application.Features;
using Banking.Gateway.Api.External.ServiceBusSender;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IServiceBusSenderService, ServiceBusSenderService>();
builder.Services.AddScoped<IProcessService, ProcessService>();

var app = builder.Build();

ApiGatewayEndpoint.GatewayEndpoint(app);

// Configure the HTTP request pipeline.



app.Run();

