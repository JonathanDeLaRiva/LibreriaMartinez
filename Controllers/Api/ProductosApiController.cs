using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaMartinez.Controllers.Api;

[ApiController]
[Route("api/productos")]
public class ProductosApiController : ControllerBase
{
    private readonly IProductoRepository _repository;

    public ProductosApiController(IProductoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<List<ProductoCatalogoDto>>> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino)
    {
        var productos = await _repository.BuscarCatalogoAsync(
            categoriaId,
            precioMax,
            soloDisponibles,
            termino);

        return Ok(productos);
    }
}