using Banking.Gateway.Api.Application.Features;
using Banking.Gateway.Api.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Gateway.Api.Api.Endpoints
{
    public static class ApiGatewayEndpoint
    {
        public static void GatewayEndpoint(this WebApplication app)
        {
            app.MapPost("/api-gateway", async ([FromBody]EndpointModel model, [FromServices] IProcessService _processService) =>
            {
                // Handle the transfer logic here
                await _processService.Execute(model);
                return model;
            });
        }
    }
}
