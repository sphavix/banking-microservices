using Banking.Transfer.Api.Application.Interfaces;
using Banking.Transfer.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DatabaseService>(options =>
{
    options.UseSqlServer(builder.Configuration["TRANSACTION_DB_CONNECTION_STRING"]);
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.



app.MapGet("/transfer", async ([FromServices] IDatabaseService databaseService) =>
{
    var data = await databaseService.Transfer.ToListAsync();
    return data;
});

app.Run();


