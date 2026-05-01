using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.DTOs;
using MilesCarRental.Application.Interfaces;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoBusquedaServicio _busquedaServicio;

    public VehiculosController(IVehiculoBusquedaServicio busquedaServicio)
    {
        _busquedaServicio = busquedaServicio;
    }

    /// <summary>
    /// Busca vehículos disponibles según ubicación de recogida y devolución.
    /// El mercado se determina por la ubicación de recogida.
    /// </summary>
    [HttpPost("buscar")]
    [ProducesResponseType(typeof(IEnumerable<VehiculoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar([FromBody] BusquedaVehiculoRequest request)
    {
        var vehiculos = await _busquedaServicio.BuscarAsync(request);
        return Ok(vehiculos);
    }
}