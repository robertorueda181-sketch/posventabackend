using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.DetalleCotizacion.Request
{
    public class ObtenerReportePorMarcaCotiRequest
    {

        [JsonPropertyName("destinationTimeZoneId")]
        [SwaggerSchema("Ubicación del usuario.")]
        public string DestinationTimeZoneId { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("lstMarcas")]
        [SwaggerSchema("Lista de marcas")]
        public int[] LstMarcas { get; set; }

        [JsonPropertyName("fechaCotizacionInicio")]
        [SwaggerSchema("Rango de Feha cotizacion inicio")]
        public DateTime? FechaCotizacionInicio { get; set; }

        [JsonPropertyName("fechaCotizacionFin")]
        [SwaggerSchema("Rango de Feha cotizacion fin")]
        public DateTime? FechaCotizacionFin { get; set; }
    }
}

