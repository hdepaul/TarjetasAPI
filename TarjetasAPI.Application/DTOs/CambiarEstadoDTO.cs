namespace TarjetasAPI.Application.DTOs;

public class CambiarEstadoDTO
{
    public int IdTarjeta { get; set; }
    public int IdNuevoEstado { get; set; }
    public string? MotivoCambio { get; set; }
}
