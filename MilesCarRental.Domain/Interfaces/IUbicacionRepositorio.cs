using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Domain.Interfaces
{
    public interface IUbicacionRepositorio
    {
        Task<Ubicacion> GetByIdAsync(Guid id);
        Task<Ubicacion> GetByCiudadAsync(string ciudad);
        Task<IEnumerable<Ubicacion>> GetAllAsync();
    }
}
