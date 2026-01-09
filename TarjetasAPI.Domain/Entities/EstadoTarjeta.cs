using TarjetasAPI.Domain.Enums;

namespace TarjetasAPI.Domain.Entities;

public class EstadoTarjeta
{
    public int IdEstado { get; set; }
    public string NombreEstado { get; set; } = null!;
    public bool Activo { get; set; }

    // Propiedad computed para obtener el enum desde el ID
    public CardState Estado => (CardState)IdEstado;

    public virtual ICollection<ClienteTarjeta> ClienteTarjetas { get; set; } = new List<ClienteTarjeta>();
    public virtual ICollection<HistorialTarjeta> HistorialTarjetasAnterior { get; set; } = new List<HistorialTarjeta>();
    public virtual ICollection<HistorialTarjeta> HistorialTarjetasNuevo { get; set; } = new List<HistorialTarjeta>();
}
