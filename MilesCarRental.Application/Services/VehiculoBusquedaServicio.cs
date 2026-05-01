using MilesCarRental.Application.DTOs;
using MilesCarRental.Application.Interfaces;
using MilesCarRental.Domain.Interfaces;

namespace MilesCarRental.Application.Services;

public class VehiculoBusquedaServicio : IVehiculoBusquedaServicio
{
    private readonly IVechiculoRepositorio _vehiculoRepositorio;
    private readonly IUbicacionRepositorio _ubicacionRepositorio;

    public VehiculoBusquedaServicio(
        IVechiculoRepositorio vehiculoRepositorio,
        IUbicacionRepositorio ubicacionRepositorio)
    {
        _vehiculoRepositorio = vehiculoRepositorio;
        _ubicacionRepositorio = ubicacionRepositorio;
    }

    public async Task<IEnumerable<VehiculoDto>> BuscarAsync(BusquedaVehiculoRequest request)
    {
        // Validar que la ciudad del cliente exista
        var ubicacionCliente = await _ubicacionRepositorio.GetByCiudadAsync(request.CiudadCliente)
            ?? throw new KeyNotFoundException($"Ciudad del cliente '{request.CiudadCliente}' no encontrada.");

        // Validar que la ciudad de recogida exista
        var ubicacionRecogida = await _ubicacionRepositorio.GetByCiudadAsync(request.CiudadRecogida)
            ?? throw new KeyNotFoundException($"Ciudad de recogida '{request.CiudadRecogida}' no encontrada.");

        // Validar que la ciudad de devolución exista
        var ubicacionDevolucion = await _ubicacionRepositorio.GetByCiudadAsync(request.CiudadDevolucion)
            ?? throw new KeyNotFoundException($"Ciudad de devolución '{request.CiudadDevolucion}' no encontrada.");

        // Regla de negocio: el mercado lo define la ciudad de recogida + ciudad del cliente
        // Si ambas ciudades son del mismo mercado, se muestran los vehículos de la ciudad de recogida
        if (ubicacionCliente.MercadoId != ubicacionRecogida.MercadoId)
            throw new InvalidOperationException(
                $"La ciudad del cliente '{request.CiudadCliente}' y la ciudad de recogida '{request.CiudadRecogida}' no pertenecen al mismo mercado.");

        // Retorna vehículos disponibles en la ciudad de recogida específicamente
        var vehiculos = await _vehiculoRepositorio.GetAvailableByUbicacionAsync(ubicacionRecogida.Id);

        return vehiculos.Select(v => new VehiculoDto(
            v.Id,
            v.Marca,
            v.Modelo,
            v.Año,
            v.Categoria,
            v.PrecioPorDia,
            v.Mercado.Moneda,
            v.Mercado.Nombre,
            v.Ubicacion.Ciudad
        ));
    }

    public async Task<IEnumerable<UbicacionDto>> ObtenerUbicacionesAsync()
    {
        var ubicaciones = await _ubicacionRepositorio.GetAllAsync();
        return ubicaciones.Select(u => new UbicacionDto(
            u.Id,
            u.Nombre,
            u.Ciudad,
            u.Pais,
            u.Mercado.Nombre
        ));
    }
}