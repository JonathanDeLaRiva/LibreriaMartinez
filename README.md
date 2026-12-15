# LibreriaMartinez - API REST de comercio electrónico

Proyecto académico de Programación Web I: API REST para una librería, desarrollada con ASP.NET Core, EF Core y PostgreSQL.

## Requisitos

- .NET SDK 10.
- PostgreSQL en ejecución.
- Base de datos `LibreriaMartinezDb`.
- Postman para probar los endpoints, o un navegador para abrir Swagger.

## Configuración

Abre una terminal en la carpeta `LibreriaMartinez` y configura la cadena de conexión usando User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=LibreriaMartinezDb;Username=postgres;Password=TU_PASSWORD"
```

Reemplaza `TU_PASSWORD` por la contraseña local de PostgreSQL. No publiques contraseñas ni cadenas de conexión con credenciales en GitHub. En un entorno de producción, configura la variable de entorno `ConnectionStrings__DefaultConnection`.

La aplicación aplica las migraciones al iniciar. También se puede actualizar la base manualmente con:

```bash
dotnet ef database update
```

Las categorías y productos iniciales están configurados con `HasData()` en `Data/ApplicationDbContext.cs` y se insertan mediante las migraciones de EF Core.

## Ejecutar

Desde la carpeta del proyecto:

```bash
dotnet run
```

La API usa el puerto HTTP `5246` con el perfil local configurado. En el entorno de desarrollo, Swagger UI está disponible en:

```text
http://localhost:5246/swagger
```

Si la terminal muestra otro puerto, utiliza el que indique el mensaje de inicio.

## Endpoints

### 1. Buscar productos

```http
GET /api/productos/buscar
```

Filtros opcionales: `categoriaId`, `precioMax`, `soloDisponibles` y `termino`.

Ejemplo combinando filtros:

```text
http://localhost:5246/api/productos/buscar?categoriaId=1&precioMax=150&soloDisponibles=true
```

Devuelve `200 OK` con los productos que cumplen los filtros, como objetos `ProductoCatalogoDto`.

### 2. Crear un pedido

```http
POST /api/pedidos
Content-Type: application/json
```

Cuerpo de ejemplo:

```json
{
  "clienteNombre": "Ana Pérez",
  "clienteEmail": "ana@example.com",
  "items": [
    {
      "productoId": 4,
      "cantidad": 2
    }
  ]
}
```

El cliente envía solo el ID del producto y la cantidad. El servidor obtiene el precio desde la base de datos, calcula el total y descuenta el stock dentro de una transacción.

Respuestas principales:

- `201 Created`: pedido creado.
- `400 Bad Request`: el cuerpo no pasa la validación.
- `404 Not Found`: algún producto no existe.
- `409 Conflict`: no hay stock suficiente.

### 3. Consultar el resumen de ventas e inventario

```http
GET /api/reportes/resumen-ecommerce
```

Devuelve `200 OK` con ingresos acumulados, total de pedidos, los tres productos más vendidos y productos con stock igual o menor a cinco. Registra pedidos de prueba antes de consultar el Top 3.

## Pruebas manuales recomendadas

1. Busca productos aplicando al menos dos filtros y guarda la respuesta `200 OK`.
2. Envía un pedido válido y guarda la respuesta `201 Created`.
3. Comprueba en PostgreSQL que el pedido y sus detalles se guardaron y que el stock disminuyó.
4. Intenta comprar más unidades de las disponibles; verifica `409 Conflict` y que no se guarde ni se descuente stock.
5. Registra al menos dos pedidos exitosos —preferiblemente con tres productos distintos— y consulta el resumen analítico.
6. Guarda capturas de las solicitudes y respuestas para incluirlas en el informe PDF de la actividad.

## Estructura principal

```text
Controllers/Api/  Controladores HTTP de productos, pedidos y reportes
Data/             ApplicationDbContext y configuración de datos iniciales
DTOs/             Contratos JSON de entrada y salida
Interfaces/       Contratos de repositorios y servicios
Migrations/       Migraciones de Entity Framework Core
Models/           Entidades POCO del dominio
Repositories/     Consultas LINQ y operaciones de persistencia
Services/         Reglas de negocio del checkout
```
