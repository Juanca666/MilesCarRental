namespace MilesCarRental.Domain.Entities
{
    public class Vehiculo
    {
        public Guid Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Año { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioPorDia { get; set; }
        public bool Disponible { get; set; }
        public Guid MercadoId { get; set; }
        public Mercado Mercado { get; set; } = null!;
        public Guid UbicacionId { get; set; }
        public Ubicacion Ubicacion { get; set; } = null!;
    }
}
