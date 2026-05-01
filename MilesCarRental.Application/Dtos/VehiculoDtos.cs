namespace MilesCarRental.Application.DTOs;

public record BusquedaVehiculoRequest(
    string CiudadCliente,
    string CiudadRecogida,
    String CiudadDevolucion
);

public record VehiculoDto(
    Guid Id,
    string Marca,
    string Modelo,
    int Año,
    string Categoria,
    decimal PrecioPorDia,
    string Moneda,
    string Mercado,
    String CiudadDisponible
);

public record UbicacionDto(
    Guid Id,
    string Nombre,
    string Ciudad,
    string Pais,
    string Mercado
);