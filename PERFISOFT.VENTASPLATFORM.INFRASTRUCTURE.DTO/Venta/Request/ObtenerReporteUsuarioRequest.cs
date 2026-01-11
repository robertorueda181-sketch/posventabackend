using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Request
{
    public class ObtenerReporteUsuarioRequest
    {
        [JsonPropertyName("destinationTimeZoneId")]
        [SwaggerSchema("Ubicación del usuario.")]
        public string DestinationTimeZoneId { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario que está consultando.")]
        public Guid IdUsuario { get; set; }

        [JsonPropertyName("lstUsuarios")]
        [SwaggerSchema("Lista de marcas")]
        public int[] LstUsuarios { get; set; }

        [JsonPropertyName("fechaVentaInicio")]
        [SwaggerSchema("Feha venta inicio")]
        public DateTime? FechaVentaInicio { get; set; }

        [JsonPropertyName("fechaVentaFin")]
        [SwaggerSchema("Feha venta fin")]
        public DateTime? FechaVentaFin { get; set; }
    }
}
