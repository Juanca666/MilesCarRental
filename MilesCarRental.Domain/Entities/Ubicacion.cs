namespace MilesCarRental.Domain.Entities
{
    public class Ubicacion
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public Guid MercadoId { get; set; }
        public Mercado Mercado { get; set; } = null!;
        public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}
