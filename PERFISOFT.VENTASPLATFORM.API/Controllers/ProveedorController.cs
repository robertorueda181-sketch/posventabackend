using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PERFISOFT.VENTASPLATFORM.APPLICATION.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request;
using Swashbuckle.AspNetCore.Annotations;

namespace PERFISOFT.VENTASPLATFORM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProveedorController : Controller
    {
        private readonly IProveedorService _proveedorService;

        public ProveedorController(IProveedorService proveedorService
                        )
        {
            _proveedorService = proveedorService;
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta la lista de los proveedores",
        OperationId = "GetAllByFilterAsync")]
        [SwaggerResponse(200, "lista de los proveedores")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("allByFilterAsync")]
        public async Task<IActionResult> GetAllByFilterAsync([FromBody] ObtenerProveedorRequest request)
        {
            return Ok(await _proveedorService.GetAllByFilterAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que valida si existe el cowrreo electronico",
        OperationId = "ExistCorreoAsync")]
        [SwaggerResponse(200, "Respuesta si existe")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("existCorreoAsync")]
        public async Task<IActionResult> ExistCorreoAsync([FromBody] ExistCorreoProveedorRequest request)
        {
            return Ok(await _proveedorService.ExistCorreoAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que valida si existe el número de documento del proveedor",
        OperationId = "ExistNumeroDocumentoAsync")]
        [SwaggerResponse(200, "Respuesta si existe")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("existNumeroDocumentoAsync")]
        public async Task<IActionResult> ExistNumeroDocumentoAsync([FromBody] ExistNumeroDocumentoProveedorRequest request)
        {
            return Ok(await _proveedorService.ExistNumeroDocumentoAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que consulta el proveedor por número de documento,razon social o por correo",
        OperationId = "GetByNumDocumentoCorreoAsync")]
        [SwaggerResponse(200, "consulta del proveedor")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpGet("byNumDocumentoCorreoAsync")]
        public async Task<IActionResult> GetByNumDocumentoCorreoAsync([FromQuery] ObtenerProveedorPorNumDocumentoCorreoRequest request)
        {
            return Ok(await _proveedorService.GetByNumDocumentoCorreoAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que agrega un nuevo proveedor",
        OperationId = "InsertAsync")]
        [SwaggerResponse(200, "Proveedor agregado correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("insertAsync")]
        public async Task<IActionResult> InsertAsync([FromBody] RegistrarProveedorRequest request)
        {
            return Ok(await _proveedorService.InsertProveedorAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que actualiza un proveedor",
        OperationId = "UpdateAsync")]
        [SwaggerResponse(200, "Proveedor actualizado correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("updateAsync")]
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizarProveedorRequest request)
        {
            return Ok(await _proveedorService.UpdateAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que actualiza si el proveedor va a estar activo o inactivo",
        OperationId = "UpdateActivoAsync")]
        [SwaggerResponse(200, "Proveedor actualizado correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("updateActivoAsync")]
        public async Task<IActionResult> UpdateActivoAsync([FromBody] ActualizarActivoProveedorRequest request)
        {
            return Ok(await _proveedorService.UpdateActivoAsync(request));
        }

        [SwaggerOperation(
        Summary = "Servicio que elimina un proveedor",
        OperationId = "DeleteAsync")]
        [SwaggerResponse(200, "Proveedor eliminado correctamente")]
        [SwaggerResponse(500, "Error interno en el servidor")]
        [HttpPost("deleteAsync")]
        public async Task<IActionResult> DeleteAsync([FromBody] EliminarProveedorRequest request)
        {
            return Ok(await _proveedorService.DeleteAsync(request));
        }

    }
}
