namespace MilesCarRental.Domain.Entities;

public class Mercado
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public ICollection<Ubicacion> Locations { get; set; } = new List<Ubicacion>();
    public ICollection<Vehiculo> Vehicles { get; set; } = new List<Vehiculo>();
}