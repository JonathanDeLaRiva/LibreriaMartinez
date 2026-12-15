using LibreriaMartinez.DTOs;
using LibreriaMartinez.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaMartinez.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosApiController(IPedidoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        var resultado = await _service.CrearAsync(dto);

        return resultado.Error switch
        {
            TipoErrorPedido.ProductoNoEncontrado =>
                NotFound(new { mensaje = resultado.Mensaje }),

            TipoErrorPedido.StockInsuficiente =>
                Conflict(new { mensaje = resultado.Mensaje }),

            _ => StatusCode(
                StatusCodes.Status201Created,
                resultado.Pedido)
        };
    }
}