using Microsoft.EntityFrameworkCore;
using TallerMecanico.Library.Core.Interfaces;
using TallerMecanico.Library.Infrastructure;
using TallerMecanico.Library.Infrastructure.Repositories;
using TallerMecanico.Library.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Registro del DbContext por inyección de dependencias (connection string en appsettings.json)
builder.Services.AddDbContext<TallerMecanicoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TallerMecanicoDB")));

// Pregunta 5: registro del patrón Repository + capa Service
builder.Services.AddScoped<IOrdenServicioRepository, OrdenServicioRepository>();
builder.Services.AddScoped<IOrdenServicioService, OrdenServicioService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
