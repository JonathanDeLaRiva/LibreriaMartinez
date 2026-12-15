using System.ComponentModel.DataAnnotations;

namespace LibreriaMartinez.DTOs;

// Respuesta del catálogo: datos que se muestran, sin devolver la entidad Producto.
public record ProductoCatalogoDto(
    int Id,
    string Nombre,
    decimal Precio,
    int Stock,
    string Categoria);

// Cada producto y cantidad que el cliente pide comprar.
public record ItemPedidoRequestDto(
    [Range(1, int.MaxValue)] int ProductoId,
    [Range(1, 1000)] int Cantidad);

// Datos que el cliente envía para crear un pedido.
public record CrearPedidoDto(
    [Required, StringLength(100)] string ClienteNombre,
    [Required, EmailAddress] string ClienteEmail,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Items);

// Resumen que la API devuelve cuando el pedido se crea correctamente.
public record PedidoConfirmadoDto(
    int PedidoId,
    DateTime Fecha,
    string Cliente,
    decimal Total,
    int TotalArticulos);

// Producto incluido en el ranking de ventas.
public record TopProductoDto(
    int ProductoId,
    string Nombre,
    int CantidadVendida,
    decimal IngresoGenerado);

// Producto que necesita reposición.
public record StockCriticoDto(
    int ProductoId,
    string Nombre,
    int StockActual);

// Respuesta completa del reporte de ventas e inventario.
public record ResumenEcommerceDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock);