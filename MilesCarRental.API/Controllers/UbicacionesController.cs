using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.DTOs;
using MilesCarRental.Application.Interfaces;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UbicacionesController : ControllerBase
{
    private readonly IVehiculoBusquedaServicio _busquedaServicio;

    public UbicacionesController(IVehiculoBusquedaServicio busquedaServicio)
    {
        _busquedaServicio = busquedaServicio;
    }

    /// <summary>
    /// Retorna todas las ubicaciones disponibles.
    /// Usa los IDs retornados para buscar vehículos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UbicacionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodas()
    {
        var ubicaciones = await _busquedaServicio.ObtenerUbicacionesAsync();
        return Ok(ubicaciones);
    }
}