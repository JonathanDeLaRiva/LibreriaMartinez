using LibreriaMartinez.DTOs;

namespace LibreriaMartinez.Interfaces;

public interface IReporteRepository
{
    Task<ResumenEcommerceDto> ObtenerResumenAsync();
}