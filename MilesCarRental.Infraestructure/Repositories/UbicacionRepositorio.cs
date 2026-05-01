using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Entities;
using MilesCarRental.Domain.Helpers;
using MilesCarRental.Domain.Interfaces;
using MilesCarRental.Infrastructure.Data;

namespace MilesCarRental.Infrastructure.Repositories;

public class UbicacionRepositorio : IUbicacionRepositorio
{
    private readonly AppDbContext _context;

    public UbicacionRepositorio(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ubicacion?> GetByIdAsync(Guid id)
    {
        return await _context.Ubicaciones
            .Include(u => u.Mercado)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Ubicacion?> GetByCiudadAsync(string ciudad)
    {
        // Trae todo a memoria y compara normalizando tildes
        var ubicaciones = await _context.Ubicaciones
            .Include(u => u.Mercado)
            .ToListAsync();

        var ciudadNormalizada = TextoHelper.QuitarTildes(ciudad);

        return ubicaciones.FirstOrDefault(u =>
            TextoHelper.QuitarTildes(u.Ciudad) == ciudadNormalizada);
    }

    public async Task<IEnumerable<Ubicacion>> GetAllAsync()
    {
        return await _context.Ubicaciones
            .Include(u => u.Mercado)
            .OrderBy(u => u.Pais)
            .ThenBy(u => u.Ciudad)
            .ToListAsync();
    }
}