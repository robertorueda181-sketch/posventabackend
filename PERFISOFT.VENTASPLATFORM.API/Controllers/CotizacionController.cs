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
    public class CotizacionController : Controller
    {
        private readonly ICotizacionService _cotizacionService;
        public CotizacionController(ICotizacionService cotiService)
        {
            _cotizacionService = cotiService;
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta la lista de Cotizaciones",
        OperationId = "GetAllByFilterAsync")]
        [SwaggerResponse(200, "lista de los clientes")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("allByFilterAsync")]
        public async Task<IActionResult> GetAllByFilterAsync([FromBody] ObtenerCotizacionRequest request)
        {
            return Ok(await _cotizacionService.GetAllByFilterAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que actualiza las Cotizaciones de Activas a Vencidas",
        OperationId = "UpdateVencidasAsync")]
        [SwaggerResponse(200, "lista de los clientes")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("updateVencidasAsync")]
        public async Task<IActionResult> UpdateVencidasAsync([FromBody] ObtenerCotizacionesVencidasRequest request)
        {
            return Ok(await _cotizacionService.UpdateVencidasAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta todos los usuarios del sistema para el filtro de busqueda",
        OperationId = "GetAllUsuariosAsync")]
        [SwaggerResponse(200, "Lista de usuarios")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpGet("allUsuariosAsync")]
        public async Task<IActionResult> GetAllUsuariosAsync()
        {
            return Ok(await _cotizacionService.GetAllUsuariosAsync());
        }

        [SwaggerOperation(
        Summary = "Servicio que agrega una nueva cotizacion con su detalle",
        OperationId = "insertAsync")]
        [SwaggerResponse(200, "Cotizacion agregada correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("insertAsync")]
        public async Task<IActionResult> InsertAsync([FromBody] RegistrarCotizacionRequest request)
        {
            return Ok(await _cotizacionService.InsertAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que Anula una Cotizacion",
        OperationId = "AnulaAsync")]
        [SwaggerResponse(200, "Cotizacion anulada correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("anulaAsync")]
        public async Task<IActionResult> AnulaAsync([FromBody] AnularCotizacionRequest request)
        {
            return Ok(await _cotizacionService.AnulaAsync(request));
        }
    }
}
