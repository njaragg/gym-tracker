using GymTracker.Business.Services;
using GymTracker.Persistence.Data;
using GymTracker.Persistence.Queries;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    "appsettings.Local.json",
    optional: true,
    reloadOnChange: true
);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("GymTrackerDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'GymTrackerDb' is not configured. Set it in appsettings or in the ConnectionStrings__GymTrackerDb environment variable."
    );
}

builder.Services.AddDbContext<GymTrackerDbContext>(options =>
    options.UseSqlServer(connectionString)
);
builder.Services.AddScoped<IEjercicioService, EjercicioService>();
builder.Services.AddScoped<IEjercicioQueries, EjercicioQueries>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
