using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request;
using Swashbuckle.AspNetCore.Annotations;

namespace PERFISOFT.VENTASPLATFORM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MetodoPagoController : Controller
    {
        private readonly IMetodoPagoService _metodoPagoService;

        public MetodoPagoController(IMetodoPagoService metodoPagoService)
        {
            _metodoPagoService = metodoPagoService;
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta la lista de los metodos de pago",
        OperationId = "GetAllByFilterAsync")]
        [SwaggerResponse(200, "lista de los metodos de pago")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpGet("allByFilterAsync")]
        public async Task<IActionResult> GetAllByFilterAsync([FromQuery] ObtenerMetodoPagoRequest request)
        {
            return Ok(await _metodoPagoService.GetAllByFilterAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta la lista de los metodos de pago para el comboBox",
        OperationId = "GetAllForComboBoxAsync")]
        [SwaggerResponse(200, "lista de los metodos de pagos para el comboBox")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpGet("allForComboBoxAsync")]
        public async Task<IActionResult> GetAllForComboBoxAsync()
        {
            return Ok(await _metodoPagoService.GetAllForComboBoxAsync());
        }

        [SwaggerOperation(
        Summary = "Servicio que agrega un metodo de pago",
        OperationId = "InsertAsync")]
        [SwaggerResponse(200, "Metodo de Pago agregado correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("insertAsync")]
        public async Task<IActionResult> InsertAsync([FromBody] RegistrarMetodoPagoRequest request)
        {
            return Ok(await _metodoPagoService.InsertAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que actualiza un metodo de pago",
        OperationId = "UpdateAsync")]
        [SwaggerResponse(200, "Metodo de Pago actualizada correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("updateAsync")]
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizarMetodoPagoRequest request)
        {
            return Ok(await _metodoPagoService.UpdateAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que actualiza si el metodo de pago va a estar activo o inactivo",
        OperationId = "UpdateActivoAsync")]
        [SwaggerResponse(200, "Metodo de Pago actualizada correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("updateActivoAsync")]
        public async Task<IActionResult> UpdateActivoAsync([FromBody] ActualizarActivoMetodoPagoRequest request)
        {
            return Ok(await _metodoPagoService.UpdateActivoAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que elimina una metodo de pago",
        OperationId = "DeleteAsync")]
        [SwaggerResponse(200, "Metodo de Pago eliminada correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("deleteAsync")]
        public async Task<IActionResult> DeleteAsync([FromBody] EliminarMetodoPagoRequest request)
        {
            return Ok(await _metodoPagoService.DeleteAsync(request));
        }
    }
}
