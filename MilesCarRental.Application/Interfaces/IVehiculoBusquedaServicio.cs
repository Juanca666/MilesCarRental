using MilesCarRental.Application.DTOs;

namespace MilesCarRental.Application.Interfaces;

public interface IVehiculoBusquedaServicio
{
    Task<IEnumerable<VehiculoDto>> BuscarAsync(BusquedaVehiculoRequest request);
    Task<IEnumerable<UbicacionDto>> ObtenerUbicacionesAsync();
}