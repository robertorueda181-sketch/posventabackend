using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request
{
    public class ObtenerCotizacionRequest
    {
        [JsonPropertyName("destinationTimeZoneId")]
        public string DestinationTimeZoneId { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario que está consultando.")]
        public Guid IdUsuario { get; set; }

        [JsonPropertyName("lstUsuario")]
        [SwaggerSchema("Lista de usuarios que realizaron las cotizaciones")]
        public string[] LstUsuario { get; set; }

        [JsonPropertyName("numeroCotizacion")]
        [SwaggerSchema("Número de la cotizacion")]
        public string? NumeroCotizacion { get; set; }

        [JsonPropertyName("fechaCotizacionInicio")]
        [SwaggerSchema("Feha inicio de la cotizacion")]
        public DateTime? FechaCotizacionInicio { get; set; }

        [JsonPropertyName("fechaCotizacionFin")]
        [SwaggerSchema("Feha fin de la cotizacion")]
        public DateTime? FechaCotizacionFin { get; set; }

        [JsonPropertyName("montoCotizacionInicio")]
        [SwaggerSchema("Monto inicio de la cotizacion")]
        public decimal? MontoCotizacionInicio { get; set; }

        [JsonPropertyName("montoCotizacionFin")]
        [SwaggerSchema("Monto fin de la cotizacion")]
        public decimal? MontoCotizacionFin { get; set; }
    }
}
