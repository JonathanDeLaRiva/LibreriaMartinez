using LibreriaMartinez.DTOs;

namespace LibreriaMartinez.Services;

public enum TipoErrorPedido
{
    Ninguno,
    ProductoNoEncontrado,
    StockInsuficiente
}

public record ResultadoPedido(
    PedidoConfirmadoDto? Pedido,
    TipoErrorPedido Error,
    string? Mensaje);