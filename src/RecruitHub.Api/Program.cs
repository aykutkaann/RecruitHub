using Microsoft.EntityFrameworkCore;
using RecruitHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);



var conn = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(conn));

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapGet("/api/healthcheck", () =>
    Results.Ok(new
    {
        status = "Healthy",
        timestamp = DateTimeOffset.UtcNow
    }));

app.Run();


