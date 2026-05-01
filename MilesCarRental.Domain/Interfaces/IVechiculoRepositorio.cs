using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Domain.Interfaces
{
    public interface IVechiculoRepositorio
    {
        Task<IEnumerable<Vehiculo>> GetAvailableByUbicacionAsync(Guid UbicacionId);
    }
}
