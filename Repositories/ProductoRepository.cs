using LibreriaMartinez.Data;
using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibreriaMartinez.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ApplicationDbContext _context;

    public ProductoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino)
    {
        var query = _context.Productos
            .AsNoTracking()
            .AsQueryable();

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (precioMax.HasValue)
            query = query.Where(p => p.Precio <= precioMax.Value);

        if (soloDisponibles == true)
            query = query.Where(p => p.Stock > 0);

        if (!string.IsNullOrWhiteSpace(termino))
        {
            var texto = termino.Trim();
            query = query.Where(p => EF.Functions.ILike(p.Nombre, $"%{texto}%"));
        }

        return await query
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoCatalogoDto(
                p.Id,
                p.Nombre,
                p.Precio,
                p.Stock,
                p.Categoria.Nombre))
            .ToListAsync();
    }
}