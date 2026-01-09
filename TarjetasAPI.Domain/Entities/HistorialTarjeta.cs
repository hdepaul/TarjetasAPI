namespace TarjetasAPI.Domain.Entities;

public class HistorialTarjeta
{
    public int IdHistorico { get; set; }
    public int IdTarjeta { get; set; }
    public int IdEstadoAnterior { get; set; }
    public int IdEstadoNuevo { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? MotivoCambio { get; set; }

    public virtual InfoTarjeta InfoTarjeta { get; set; } = null!;
    public virtual EstadoTarjeta EstadoAnterior { get; set; } = null!;
    public virtual EstadoTarjeta EstadoNuevo { get; set; } = null!;
}
