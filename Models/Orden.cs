namespace EcommerceApi.Models;

public class Orden
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal TotalMxn { get; set; }
    public string MetodoEnvio { get; set; } = "Estandar";
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
}
