using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecruitHub.Api.Extensions;
using RecruitHub.Api.Validators;
using RecruitHub.Core.Common.Entities;
using RecruitHub.Core.Repositories;
using RecruitHub.Infrastructure.Data;
using RecruitHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);



var conn = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(conn));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCompanyRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateJobRequestValidator>();


builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();



var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// health check
app.MapGet("/api/healthcheck", () =>
    Results.Ok(new
    {
        status = "Healthy",
        timestamp = DateTimeOffset.UtcNow
    }));


// Company endpoints

app.MapCompanyEndpoints();

//Job endpoints

app.MapJobEnpoints();

app.Run();


