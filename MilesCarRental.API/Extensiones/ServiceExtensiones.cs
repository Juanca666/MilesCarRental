using Microsoft.EntityFrameworkCore;
using MilesCarRental.Application.Interfaces;
using MilesCarRental.Application.Services;
using MilesCarRental.Domain.Interfaces;
using MilesCarRental.Infrastructure.Data;
using MilesCarRental.Infrastructure.Repositories;
using System;

namespace MilesCarRental.API.Extensiones;

public static class ServiceExtensiones
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        // EF Core + SQL Server
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("Default")));

        // Repositorios
        services.AddScoped<IVechiculoRepositorio, VehiculoRepositorio>();
        services.AddScoped<IUbicacionRepositorio, UbicacionRepositorio>();

        // Servicios de aplicación
        services.AddScoped<IVehiculoBusquedaServicio, VehiculoBusquedaServicio>();

        return services;
    }
}