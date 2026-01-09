using Microsoft.EntityFrameworkCore;
using TarjetasAPI.Application.Interfaces;
using TarjetasAPI.Domain.Entities;

namespace TarjetasAPI.Infrastructure.Repositories;

public class TarjetaRepository : ITarjetaRepository
{
    private readonly TarjetasDbContext _context;

    public TarjetaRepository(TarjetasDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClienteTarjeta>> GetAllTarjetasConRelacionesAsync()
    {
        return await _context.ClienteTarjetas
            .Include(ct => ct.Cliente)
            .Include(ct => ct.InfoTarjeta)
            .Include(ct => ct.EstadoActual)
            .ToListAsync();
    }

    public async Task<ClienteTarjeta?> GetTarjetaByIdAsync(int idTarjeta)
    {
        return await _context.ClienteTarjetas
            .Include(ct => ct.EstadoActual)
            .FirstOrDefaultAsync(ct => ct.IdTarjeta == idTarjeta);
    }

    public async Task<IEnumerable<ClienteTarjeta>> GetTarjetasNoVencidasPorClienteAsync(int idCliente)
    {
        var fechaActual = DateOnly.FromDateTime(DateTime.Now);

        return await _context.ClienteTarjetas
            .Include(ct => ct.Cliente)
            .Include(ct => ct.InfoTarjeta)
            .Include(ct => ct.EstadoActual)
            .Where(ct => ct.IdCliente == idCliente && ct.InfoTarjeta.Vencimiento >= fechaActual)
            .ToListAsync();
    }

    public async Task<IEnumerable<EstadoTarjeta>> GetEstadosActivosAsync()
    {
        return await _context.EstadoTarjetas
            .Where(e => e.Activo)
            .ToListAsync();
    }

    public async Task ActualizarEstadoTarjetaAsync(int idTarjeta, int idNuevoEstado)
    {
        var clienteTarjeta = await _context.ClienteTarjetas
            .FirstOrDefaultAsync(ct => ct.IdTarjeta == idTarjeta);

        if (clienteTarjeta != null)
        {
            clienteTarjeta.IdEstadoActual = idNuevoEstado;
        }
    }

    public async Task AgregarHistorialAsync(HistorialTarjeta historial)
    {
        await _context.HistorialTarjetas.AddAsync(historial);
    }

    public async Task<IEnumerable<HistorialTarjeta>> GetHistorialByTarjetaIdAsync(int idTarjeta)
    {
        return await _context.HistorialTarjetas
            .Include(h => h.InfoTarjeta)
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.IdTarjeta == idTarjeta)
            .OrderByDescending(h => h.FechaCambio)
            .ToListAsync();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
