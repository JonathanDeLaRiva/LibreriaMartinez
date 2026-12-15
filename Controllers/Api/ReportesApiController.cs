using LibreriaMartinez.DTOs;
using LibreriaMartinez.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaMartinez.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly IReporteRepository _repository;

    public ReportesApiController(IReporteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("resumen-ecommerce")]
    public async Task<ActionResult<ResumenEcommerceDto>> ObtenerResumen()
    {
        var resumen = await _repository.ObtenerResumenAsync();
        return Ok(resumen);
    }
}