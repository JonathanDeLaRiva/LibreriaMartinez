using LibreriaMartinez.DTOs;
using LibreriaMartinez.Services;

namespace LibreriaMartinez.Interfaces;

public interface IPedidoRepository
{
    Task<ResultadoPedido> CrearAtomicoAsync(CrearPedidoDto dto);
}