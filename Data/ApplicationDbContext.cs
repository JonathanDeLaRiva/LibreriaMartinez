using Microsoft.EntityFrameworkCore;
using LibreriaMartinez.Models;

namespace LibreriaMartinez.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Libros y Literatura" },
            new Categoria { Id = 2, Nombre = "Papelería y Cuadernos" },
            new Categoria { Id = 3, Nombre = "Escritura y Dibujo Técnico" });

        modelBuilder.Entity<Producto>().HasData(
            new Producto
            {
                Id = 1,
                Nombre = "Cien Años de Soledad - Edición Conmemorativa",
                Precio = 120.00m,
                Stock = 15,
                CategoriaId = 1
            },
            new Producto
            {
                Id = 2,
                Nombre = "Clean Code - Robert C. Martin",
                Precio = 280.00m,
                Stock = 4,
                CategoriaId = 1
            },
            new Producto
            {
                Id = 3,
                Nombre = "El Principito - Tapa Dura",
                Precio = 65.50m,
                Stock = 25,
                CategoriaId = 1
            },
            new Producto
            {
                Id = 4,
                Nombre = "Cuaderno Universitario Espiral 100 Hojas",
                Precio = 18.00m,
                Stock = 50,
                CategoriaId = 2
            },
            new Producto
            {
                Id = 5,
                Nombre = "Resma Papel Bond A4 75g (500 hojas)",
                Precio = 42.00m,
                Stock = 3,
                CategoriaId = 2
            },
            new Producto
            {
                Id = 6,
                Nombre = "Agenda Ejecutiva 2026 Empastada",
                Precio = 85.00m,
                Stock = 0,
                CategoriaId = 2
            },
            new Producto
            {
                Id = 7,
                Nombre = "Set Estilógrafos Técnicos 0.1 - 0.8 mm",
                Precio = 145.00m,
                Stock = 8,
                CategoriaId = 3
            },
            new Producto
            {
                Id = 8,
                Nombre = "Bolígrafo Gel Negro Punta Fina (Caja x12)",
                Precio = 36.00m,
                Stock = 2,
                CategoriaId = 3
            });
    }
}