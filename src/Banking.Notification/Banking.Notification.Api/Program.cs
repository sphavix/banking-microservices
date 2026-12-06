using Banking.Notification.Api.Application.Interfaces;
using Banking.Notification.Api.Domain.Entities;
using Banking.Notification.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.



app.MapGet("/notification", async ([FromServices] IDatabaseService databaseService) =>
{
    var notificafion = new NotificationEntity
    {
        CorrelationId = Guid.NewGuid().ToString(),
        Content = "This is a test notification",
        TransactionState = true,
        Type = "Email",
        CustomerId = 1
    };
    
    await databaseService.AddAsync(notificafion);

    var notifications = await databaseService.GetAllAsync();

    return Results.Ok(notifications);
});

app.Run();

