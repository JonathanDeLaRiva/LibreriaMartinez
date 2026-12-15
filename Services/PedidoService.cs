using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;

namespace LibreriaMartinez.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repository;

    public PedidoService(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public Task<ResultadoPedido> CrearAsync(CrearPedidoDto dto)
    {
        // Si el cliente repite el mismo producto en varias líneas,
        // combina las cantidades antes de comprobar y descontar el stock.
        var itemsAgrupados = dto.Items
            .GroupBy(item => item.ProductoId)
            .Select(grupo => new ItemPedidoRequestDto(
                grupo.Key,
                grupo.Sum(item => item.Cantidad)))
            .ToList();

        var pedidoNormalizado = dto with { Items = itemsAgrupados };

        return _repository.CrearAtomicoAsync(pedidoNormalizado);
    }
}