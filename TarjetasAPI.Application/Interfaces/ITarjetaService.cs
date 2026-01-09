using TarjetasAPI.Application.DTOs;

namespace TarjetasAPI.Application.Interfaces;

public interface ITarjetaService
{
    Task<IEnumerable<TarjetaGridDTO>> ObtenerTarjetasParaGridAsync();
    Task<IEnumerable<TarjetaGridDTO>> ObtenerTarjetasNoVencidasPorClienteAsync(int idCliente);
    Task<IEnumerable<EstadoDTO>> ObtenerEstadosAsync();
    Task<bool> CambiarEstadoTarjetaAsync(CambiarEstadoDTO dto);
    Task<IEnumerable<HistorialTarjetaDTO>> ObtenerHistorialPorTarjetaAsync(int idTarjeta);
}
