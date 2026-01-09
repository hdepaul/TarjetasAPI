namespace TarjetasAPI.Domain.Entities;

public class ClienteTarjeta
{
    public int IdCliente { get; set; }
    public int IdTarjeta { get; set; }
    public int IdEstadoActual { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;
    public virtual InfoTarjeta InfoTarjeta { get; set; } = null!;
    public virtual EstadoTarjeta EstadoActual { get; set; } = null!;
}
