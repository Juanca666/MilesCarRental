using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();
        if (await context.Mercados.AnyAsync()) return;

        // Mercados con moneda
        var mercadoCO = new Mercado { Id = Guid.NewGuid(), Nombre = "Colombia", Codigo = "CO", Moneda = "COP" };
        var mercadoMX = new Mercado { Id = Guid.NewGuid(), Nombre = "México", Codigo = "MX", Moneda = "USD" };
        var mercadoUS = new Mercado { Id = Guid.NewGuid(), Nombre = "Estados Unidos", Codigo = "US", Moneda = "USD" };

        await context.Mercados.AddRangeAsync(mercadoCO, mercadoMX, mercadoUS);

        // Ubicaciones
        var bogota = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto El Dorado", Ciudad = "Bogotá", Pais = "Colombia", MercadoId = mercadoCO.Id };
        var medellin = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto José M. Córdova", Ciudad = "Medellín", Pais = "Colombia", MercadoId = mercadoCO.Id };
        var cali = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto Alfonso Bonilla", Ciudad = "Cali", Pais = "Colombia", MercadoId = mercadoCO.Id };
        var cdmx = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto AICM", Ciudad = "Ciudad de México", Pais = "México", MercadoId = mercadoMX.Id };
        var cancun = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto de Cancún", Ciudad = "Cancún", Pais = "México", MercadoId = mercadoMX.Id };
        var monterrey = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto de Monterrey", Ciudad = "Monterrey", Pais = "México", MercadoId = mercadoMX.Id };
        var miami = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto Internacional Miami", Ciudad = "Miami", Pais = "USA", MercadoId = mercadoUS.Id };
        var newYork = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto JFK", Ciudad = "Nueva York", Pais = "USA", MercadoId = mercadoUS.Id };
        var losAngeles = new Ubicacion { Id = Guid.NewGuid(), Nombre = "Aeropuerto LAX", Ciudad = "Los Ángeles", Pais = "USA", MercadoId = mercadoUS.Id };

        await context.Ubicaciones.AddRangeAsync(bogota, medellin, cali, cdmx, cancun, monterrey, miami, newYork, losAngeles);

        // Vehículos
        var vehiculos = new List<Vehiculo>
        {

            // Bogotá
            new() { Id = Guid.NewGuid(), Marca = "Chevrolet", Modelo = "Spark",    Año = 2023, Categoria = "Económico", PrecioPorDia = 120000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = bogota.Id },
            new() { Id = Guid.NewGuid(), Marca = "Toyota",    Modelo = "Corolla",  Año = 2023, Categoria = "Sedán",     PrecioPorDia = 250000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = bogota.Id },
            new() { Id = Guid.NewGuid(), Marca = "Mercedes",  Modelo = "Clase C",  Año = 2024, Categoria = "Lujo",      PrecioPorDia = 850000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = bogota.Id },
            // Medellín
            new() { Id = Guid.NewGuid(), Marca = "Renault",   Modelo = "Logan",    Año = 2022, Categoria = "Económico", PrecioPorDia = 130000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = medellin.Id },
            new() { Id = Guid.NewGuid(), Marca = "Mazda",     Modelo = "CX-5",     Año = 2024, Categoria = "SUV",       PrecioPorDia = 380000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = medellin.Id },
            new() { Id = Guid.NewGuid(), Marca = "Ford",      Modelo = "Explorer", Año = 2023, Categoria = "SUV",       PrecioPorDia = 450000.00m, Disponible = false, MercadoId = mercadoCO.Id, UbicacionId = medellin.Id },
            // Cali
            new() { Id = Guid.NewGuid(), Marca = "Renault",   Modelo = "Sandero",  Año = 2023, Categoria = "Económico", PrecioPorDia = 115000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = cali.Id },
            new() { Id = Guid.NewGuid(), Marca = "Kia",       Modelo = "Picanto",  Año = 2024, Categoria = "Económico", PrecioPorDia = 110000.00m, Disponible = true,  MercadoId = mercadoCO.Id, UbicacionId = cali.Id },

            // Ciudad de México
            new() { Id = Guid.NewGuid(), Marca = "Nissan",     Modelo = "Versa",   Año = 2023, Categoria = "Económico", PrecioPorDia = 35000.00m,  Disponible = true,  MercadoId = mercadoMX.Id, UbicacionId = cdmx.Id },
            new() { Id = Guid.NewGuid(), Marca = "Volkswagen", Modelo = "Jetta",   Año = 2024, Categoria = "Sedán",     PrecioPorDia = 55000.00m,  Disponible = true,  MercadoId = mercadoMX.Id, UbicacionId = cdmx.Id },
            // Cancún
            new() { Id = Guid.NewGuid(), Marca = "Chevrolet",  Modelo = "Equinox", Año = 2023, Categoria = "SUV",       PrecioPorDia = 75000.00m,  Disponible = true,  MercadoId = mercadoMX.Id, UbicacionId = cancun.Id },
            new() { Id = Guid.NewGuid(), Marca = "BMW",        Modelo = "Serie 3", Año = 2024, Categoria = "Lujo",      PrecioPorDia = 180000.00m, Disponible = true,  MercadoId = mercadoMX.Id, UbicacionId = cancun.Id },
            // Monterrey
            new() { Id = Guid.NewGuid(), Marca = "Nissan",     Modelo = "Kicks",   Año = 2024, Categoria = "SUV",       PrecioPorDia = 65000.00m,  Disponible = true,  MercadoId = mercadoMX.Id, UbicacionId = monterrey.Id },

            // Miami
            new() { Id = Guid.NewGuid(), Marca = "Toyota",   Modelo = "Camry",    Año = 2024, Categoria = "Sedán",     PrecioPorDia = 95000.00m,  Disponible = true,  MercadoId = mercadoUS.Id, UbicacionId = miami.Id },
            new() { Id = Guid.NewGuid(), Marca = "Tesla",    Modelo = "Model 3",  Año = 2024, Categoria = "Eléctrico", PrecioPorDia = 160000.00m, Disponible = true,  MercadoId = mercadoUS.Id, UbicacionId = miami.Id },
            // Nueva York
            new() { Id = Guid.NewGuid(), Marca = "Ford",     Modelo = "Mustang",  Año = 2024, Categoria = "Deportivo", PrecioPorDia = 180000.00m, Disponible = true,  MercadoId = mercadoUS.Id, UbicacionId = newYork.Id },
            new() { Id = Guid.NewGuid(), Marca = "Cadillac", Modelo = "Escalade", Año = 2024, Categoria = "Lujo",      PrecioPorDia = 350000.00m, Disponible = false, MercadoId = mercadoUS.Id, UbicacionId = newYork.Id },
            // Los Ángeles
            new() { Id = Guid.NewGuid(), Marca = "Jeep",     Modelo = "Wrangler", Año = 2024, Categoria = "SUV",       PrecioPorDia = 140000.00m, Disponible = true,  MercadoId = mercadoUS.Id, UbicacionId = losAngeles.Id },
            new() { Id = Guid.NewGuid(), Marca = "Tesla",    Modelo = "Model Y",  Año = 2024, Categoria = "Eléctrico", PrecioPorDia = 175000.00m, Disponible = true,  MercadoId = mercadoUS.Id, UbicacionId = losAngeles.Id },
        };

        await context.Vehiculos.AddRangeAsync(vehiculos);
        await context.SaveChangesAsync();
    }
}