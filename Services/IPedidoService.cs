using LibreriaMartinez.DTOs;

namespace LibreriaMartinez.Services;

public interface IPedidoService
{
    Task<ResultadoPedido> CrearAsync(CrearPedidoDto dto);
}