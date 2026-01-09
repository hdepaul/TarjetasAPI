namespace TarjetasAPI.Domain.Entities;

public class Cliente
{
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = null!;
    public string Documento { get; set; } = null!;

    public virtual ICollection<ClienteTarjeta> ClienteTarjetas { get; set; } = new List<ClienteTarjeta>();
}
