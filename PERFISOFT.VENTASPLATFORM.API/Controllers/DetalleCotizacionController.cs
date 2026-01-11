using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request;
using Swashbuckle.AspNetCore.Annotations;

namespace PERFISOFT.VENTASPLATFORM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DetalleCotizacionController : Controller
    {
        private readonly IDetalleCotizacionService _detalleCotizacionService;

        public DetalleCotizacionController(IDetalleCotizacionService detalleCotiService)
        {
            _detalleCotizacionService = detalleCotiService;
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta el detalle el detalle de la cotizacion por identificador",
        OperationId = "GetDetalleAsync")]
        [SwaggerResponse(200, "Detalle de la cotizacion")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpGet("detalleAsync")]
        public async Task<IActionResult> GetDetalleAsync([FromQuery] ObtenerDetalleCotizacionRequest request)
        {
            return Ok(await _detalleCotizacionService.GetDetalleAsync(request));
        }
    }
}
