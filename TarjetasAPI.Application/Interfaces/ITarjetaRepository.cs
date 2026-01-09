using TarjetasAPI.Domain.Entities;

namespace TarjetasAPI.Application.Interfaces;

public interface ITarjetaRepository
{
    Task<IEnumerable<ClienteTarjeta>> GetAllTarjetasConRelacionesAsync();
    Task<ClienteTarjeta?> GetTarjetaByIdAsync(int idTarjeta);
    Task<IEnumerable<ClienteTarjeta>> GetTarjetasNoVencidasPorClienteAsync(int idCliente);
    Task<IEnumerable<EstadoTarjeta>> GetEstadosActivosAsync();
    Task ActualizarEstadoTarjetaAsync(int idTarjeta, int idNuevoEstado);
    Task AgregarHistorialAsync(HistorialTarjeta historial);
    Task<IEnumerable<HistorialTarjeta>> GetHistorialByTarjetaIdAsync(int idTarjeta);
    Task<int> SaveChangesAsync();
}
