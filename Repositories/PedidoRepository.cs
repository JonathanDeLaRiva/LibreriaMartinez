using LibreriaMartinez.Data;
using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;
using LibreriaMartinez.Models;
using LibreriaMartinez.Services;
using Microsoft.EntityFrameworkCore;

namespace LibreriaMartinez.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoPedido> CrearAtomicoAsync(CrearPedidoDto dto)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        var productosIds = dto.Items
            .Select(item => item.ProductoId)
            .Distinct()
            .ToList();

        var productos = await _context.Productos
            .Where(producto => productosIds.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);

        // Primero verifica todo; todavía no modifica el stock.
        foreach (var item in dto.Items)
        {
            if (!productos.TryGetValue(item.ProductoId, out var producto))
            {
                await tx.RollbackAsync();
                return new ResultadoPedido(
                    null,
                    TipoErrorPedido.ProductoNoEncontrado,
                    $"No existe el producto {item.ProductoId}.");
            }

            var cantidadSolicitada = dto.Items
                .Where(x => x.ProductoId == item.ProductoId)
                .Sum(x => x.Cantidad);

            if (producto.Stock < cantidadSolicitada)
            {
                await tx.RollbackAsync();
                return new ResultadoPedido(
                    null,
                    TipoErrorPedido.StockInsuficiente,
                    $"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
            }
        }

        var pedido = new Pedido
        {
            ClienteNombre = dto.ClienteNombre,
            ClienteEmail = dto.ClienteEmail
        };

        foreach (var item in dto.Items)
        {
            var producto = productos[item.ProductoId];
            var subtotal = producto.Precio * item.Cantidad;

            producto.Stock -= item.Cantidad;
            pedido.Total += subtotal;

            pedido.Detalles.Add(new DetallePedido
            {
                Producto = producto,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = subtotal
            });
        }

        _context.Pedidos.Add(pedido);

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var respuesta = new PedidoConfirmadoDto(
            pedido.Id,
            pedido.Fecha,
            pedido.ClienteNombre,
            pedido.Total,
            dto.Items.Sum(item => item.Cantidad));

        return new ResultadoPedido(
            respuesta,
            TipoErrorPedido.Ninguno,
            null);
    }
}