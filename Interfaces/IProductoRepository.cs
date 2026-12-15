using LibreriaMartinez.DTOs;

namespace LibreriaMartinez.Interfaces;

public interface IProductoRepository
{
    Task<List<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino);
}