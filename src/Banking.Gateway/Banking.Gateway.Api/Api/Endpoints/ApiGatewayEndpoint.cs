using Banking.Gateway.Api.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banking.Gateway.Api.Api.Endpoints
{
    public static class ApiGatewayEndpoint
    {
        public static void GatewayEndpoint(this WebApplication app)
        {
            app.MapPost("/api-gateway", async ([FromBody]EndpointModel model) =>
            {
                // Handle the transfer logic here
                return model;
            });
        }
    }
}
