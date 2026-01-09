namespace TarjetasAPI.Application.DTOs;

public class TarjetaGridDTO
{
    public int IdTarjeta { get; set; }
    public string NumeroTarjeta { get; set; } = null!;
    public string NombreEmbozado { get; set; } = null!;
    public DateOnly Vencimiento { get; set; }
    public string NombreCliente { get; set; } = null!;
    public string DocumentoCliente { get; set; } = null!;
    public int IdEstadoActual { get; set; }
    public string EstadoActual { get; set; } = null!;
}
