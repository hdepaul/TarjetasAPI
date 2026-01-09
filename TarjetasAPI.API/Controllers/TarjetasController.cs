using Microsoft.AspNetCore.Mvc;
using TarjetasAPI.Application.DTOs;
using TarjetasAPI.Application.Interfaces;

namespace TarjetasAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarjetasController : ControllerBase
{
    private readonly ITarjetaService _tarjetaService;

    public TarjetasController(ITarjetaService tarjetaService)
    {
        _tarjetaService = tarjetaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TarjetaGridDTO>>> GetTarjetas()
    {
        var tarjetas = await _tarjetaService.ObtenerTarjetasParaGridAsync();
        return Ok(tarjetas);
    }

    [HttpGet("cliente/{idCliente}/no-vencidas")]
    public async Task<ActionResult<IEnumerable<TarjetaGridDTO>>> GetTarjetasNoVencidasPorCliente(int idCliente)
    {
        var tarjetas = await _tarjetaService.ObtenerTarjetasNoVencidasPorClienteAsync(idCliente);
        return Ok(tarjetas);
    }

    [HttpGet("estados")]
    public async Task<ActionResult<IEnumerable<EstadoDTO>>> GetEstados()
    {
        var estados = await _tarjetaService.ObtenerEstadosAsync();
        return Ok(estados);
    }

    [HttpPut("cambiar-estado")]
    public async Task<ActionResult> CambiarEstado([FromBody] CambiarEstadoDTO dto)
    {
        await _tarjetaService.CambiarEstadoTarjetaAsync(dto);
        return Ok(new { mensaje = "Estado actualizado correctamente" });
    }

    [HttpGet("historial/{idTarjeta}")]
    public async Task<ActionResult<IEnumerable<HistorialTarjetaDTO>>> GetHistorialPorTarjeta(int idTarjeta)
    {
        var historial = await _tarjetaService.ObtenerHistorialPorTarjetaAsync(idTarjeta);
        return Ok(historial);
    }
}
