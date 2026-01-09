namespace TarjetasAPI.Domain.Entities;

public class InfoTarjeta
{
    public int IdTarjeta { get; set; }
    public string NumeroTarjeta { get; set; } = null!;
    public DateOnly Vencimiento { get; set; }
    public string CodigoSeguridad { get; set; } = null!;
    public string? NombreEmbozado { get; set; }

    public virtual ClienteTarjeta? ClienteTarjeta { get; set; }
    public virtual ICollection<HistorialTarjeta> HistorialTarjetas { get; set; } = new List<HistorialTarjeta>();
}
