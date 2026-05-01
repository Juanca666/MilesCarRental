using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Mercado> Mercados => Set<Mercado>();
    public DbSet<Ubicacion> Ubicaciones => Set<Ubicacion>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Mercado>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Nombre).IsRequired().HasMaxLength(100);
            e.Property(m => m.Codigo).IsRequired().HasMaxLength(10);
        });

        modelBuilder.Entity<Ubicacion>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Nombre).IsRequired().HasMaxLength(150);
            e.Property(u => u.Ciudad).IsRequired().HasMaxLength(100);
            e.Property(u => u.Pais).IsRequired().HasMaxLength(100);
            e.HasOne(u => u.Mercado)
             .WithMany(m => m.Locations)
             .HasForeignKey(u => u.MercadoId);
        });

        modelBuilder.Entity<Vehiculo>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.Marca).IsRequired().HasMaxLength(80);
            e.Property(v => v.Modelo).IsRequired().HasMaxLength(80);
            e.Property(v => v.Categoria).IsRequired().HasMaxLength(50);
            e.Property(v => v.PrecioPorDia).HasPrecision(10, 2);

            // Relación con Mercado
            e.HasOne(v => v.Mercado)
             .WithMany(m => m.Vehicles)
             .HasForeignKey(v => v.MercadoId)
             .OnDelete(DeleteBehavior.NoAction); 

            // Relación con Ubicacion
            e.HasOne(v => v.Ubicacion)
             .WithMany(u => u.Vehiculos)
             .HasForeignKey(v => v.UbicacionId)
             .OnDelete(DeleteBehavior.NoAction); 
        });
    }
}