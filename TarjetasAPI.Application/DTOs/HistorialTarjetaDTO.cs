namespace TarjetasAPI.Application.DTOs;

public class HistorialTarjetaDTO
{
    public int IdHistorico { get; set; }
    public int IdTarjeta { get; set; }
    public string NumeroTarjeta { get; set; } = null!;
    public string EstadoAnterior { get; set; } = null!;
    public string EstadoNuevo { get; set; } = null!;
    public DateTime FechaCambio { get; set; }
    public string? MotivoCambio { get; set; }
}
