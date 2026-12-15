using LibreriaMartinez.Data;
using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibreriaMartinez.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly ApplicationDbContext _context;

    public ReporteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ResumenEcommerceDto> ObtenerResumenAsync()
    {
        var ingresos = await _context.Pedidos
            .AsNoTracking()
            .Select(p => (decimal?)p.Total)
            .SumAsync() ?? 0m;

        var totalPedidos = await _context.Pedidos
            .AsNoTracking()
            .CountAsync();

        var topProductos = await _context.DetallesPedido
            .AsNoTracking()
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .OrderByDescending(g => g.Sum(d => d.Cantidad))
            .ThenBy(g => g.Key.Nombre)
            .Take(3)
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(d => d.Cantidad),
                g.Sum(d => d.Subtotal)))
            .ToListAsync();

        var alertasStock = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .Select(p => new StockCriticoDto(
                p.Id,
                p.Nombre,
                p.Stock))
            .ToListAsync();

        return new ResumenEcommerceDto(
            ingresos,
            totalPedidos,
            topProductos,
            alertasStock);
    }
}