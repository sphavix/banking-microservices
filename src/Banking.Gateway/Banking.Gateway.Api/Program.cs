using Banking.Gateway.Api.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

ApiGatewayEndpoint.GatewayEndpoint(app);

// Configure the HTTP request pipeline.



app.Run();

