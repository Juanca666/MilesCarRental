using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Entities;
using MilesCarRental.Domain.Interfaces;
using MilesCarRental.Infrastructure.Data;

namespace MilesCarRental.Infrastructure.Repositories;

public class VehiculoRepositorio : IVechiculoRepositorio
{
    private readonly AppDbContext _context;

    public VehiculoRepositorio(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehiculo>> GetAvailableByUbicacionAsync(Guid ubicacionId)
    {
        return await _context.Vehiculos
            .Include(v => v.Mercado)
            .Include(v => v.Ubicacion)
            .Where(v => v.UbicacionId == ubicacionId && v.Disponible)
            .OrderBy(v => v.PrecioPorDia)
            .ToListAsync();
    }
}