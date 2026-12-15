using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibreriaMartinez.Migrations
{
    /// <inheritdoc />
    public partial class DatosInicialesHasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                INSERT INTO "Categorias" ("Id", "Nombre") VALUES
                    (1, 'Libros y Literatura'),
                    (2, 'Papelería y Cuadernos'),
                    (3, 'Escritura y Dibujo Técnico')
                ON CONFLICT ("Id") DO NOTHING;

                INSERT INTO "Productos" ("Id", "Nombre", "Precio", "Stock", "CategoriaId") VALUES
                    (1, 'Cien Años de Soledad - Edición Conmemorativa', 120.00, 15, 1),
                    (2, 'Clean Code - Robert C. Martin', 280.00, 4, 1),
                    (3, 'El Principito - Tapa Dura', 65.50, 25, 1),
                    (4, 'Cuaderno Universitario Espiral 100 Hojas', 18.00, 50, 2),
                    (5, 'Resma Papel Bond A4 75g (500 hojas)', 42.00, 3, 2),
                    (6, 'Agenda Ejecutiva 2026 Empastada', 85.00, 0, 2),
                    (7, 'Set Estilógrafos Técnicos 0.1 - 0.8 mm', 145.00, 8, 3),
                    (8, 'Bolígrafo Gel Negro Punta Fina (Caja x12)', 36.00, 2, 3)
                ON CONFLICT ("Id") DO NOTHING;

                SELECT setval(
                    pg_get_serial_sequence('"Categorias"', 'Id'),
                    COALESCE(MAX("Id"), 1),
                    MAX("Id") IS NOT NULL)
                FROM "Categorias";

                SELECT setval(
                    pg_get_serial_sequence('"Productos"', 'Id'),
                    COALESCE(MAX("Id"), 1),
                    MAX("Id") IS NOT NULL)
                FROM "Productos";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Seed rows may predate this migration, so rollback must preserve them.
        }
    }
}
