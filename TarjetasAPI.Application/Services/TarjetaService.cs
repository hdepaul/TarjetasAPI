using TarjetasAPI.Application.DTOs;
using TarjetasAPI.Application.Exceptions;
using TarjetasAPI.Application.Interfaces;
using TarjetasAPI.Domain.Entities;

namespace TarjetasAPI.Application.Services;

public class TarjetaService : ITarjetaService
{
    private readonly ITarjetaRepository _repository;

    public TarjetaService(ITarjetaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TarjetaGridDTO>> ObtenerTarjetasParaGridAsync()
    {
        var tarjetas = await _repository.GetAllTarjetasConRelacionesAsync();

        return tarjetas.Select(ct => new TarjetaGridDTO
        {
            IdTarjeta = ct.IdTarjeta,
            NumeroTarjeta = ct.InfoTarjeta.NumeroTarjeta,
            NombreEmbozado = ct.InfoTarjeta.NombreEmbozado ?? string.Empty,
            Vencimiento = ct.InfoTarjeta.Vencimiento,
            NombreCliente = ct.Cliente.NombreCliente,
            DocumentoCliente = ct.Cliente.Documento,
            IdEstadoActual = ct.IdEstadoActual,
            EstadoActual = ct.EstadoActual.NombreEstado
        });
    }

    public async Task<IEnumerable<TarjetaGridDTO>> ObtenerTarjetasNoVencidasPorClienteAsync(int idCliente)
    {
        var tarjetas = await _repository.GetTarjetasNoVencidasPorClienteAsync(idCliente);

        return tarjetas.Select(ct => new TarjetaGridDTO
        {
            IdTarjeta = ct.IdTarjeta,
            NumeroTarjeta = ct.InfoTarjeta.NumeroTarjeta,
            NombreEmbozado = ct.InfoTarjeta.NombreEmbozado ?? string.Empty,
            Vencimiento = ct.InfoTarjeta.Vencimiento,
            NombreCliente = ct.Cliente.NombreCliente,
            DocumentoCliente = ct.Cliente.Documento,
            IdEstadoActual = ct.IdEstadoActual,
            EstadoActual = ct.EstadoActual.NombreEstado
        });
    }

    public async Task<IEnumerable<EstadoDTO>> ObtenerEstadosAsync()
    {
        var estados = await _repository.GetEstadosActivosAsync();

        return estados.Select(e => new EstadoDTO
        {
            IdEstado = e.IdEstado,
            NombreEstado = e.NombreEstado
        });
    }

    public async Task<bool> CambiarEstadoTarjetaAsync(CambiarEstadoDTO dto)
    {
        var tarjeta = await _repository.GetTarjetaByIdAsync(dto.IdTarjeta);

        if (tarjeta == null)
        {
            throw new NotFoundException("Tarjeta", dto.IdTarjeta);
        }

        var estadoAnterior = tarjeta.IdEstadoActual;

        await _repository.ActualizarEstadoTarjetaAsync(dto.IdTarjeta, dto.IdNuevoEstado);

        var historial = new HistorialTarjeta
        {
            IdTarjeta = dto.IdTarjeta,
            IdEstadoAnterior = estadoAnterior,
            IdEstadoNuevo = dto.IdNuevoEstado,
            FechaCambio = DateTime.Now,
            MotivoCambio = dto.MotivoCambio
        };

        await _repository.AgregarHistorialAsync(historial);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<HistorialTarjetaDTO>> ObtenerHistorialPorTarjetaAsync(int idTarjeta)
    {
        var historial = await _repository.GetHistorialByTarjetaIdAsync(idTarjeta);

        return historial.Select(h => new HistorialTarjetaDTO
        {
            IdHistorico = h.IdHistorico,
            IdTarjeta = h.IdTarjeta,
            NumeroTarjeta = h.InfoTarjeta.NumeroTarjeta,
            EstadoAnterior = h.EstadoAnterior.NombreEstado,
            EstadoNuevo = h.EstadoNuevo.NombreEstado,
            FechaCambio = h.FechaCambio,
            MotivoCambio = h.MotivoCambio
        });
    }
}
