using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request
{
    public class RegistrarCotizacionRequest
    {
        [JsonPropertyName("destinationTimeZoneIdRegistro")]
        [SwaggerSchema("Localización del registro")]
        public string DestinationTimeZoneIdRegistro { get; set; }

        [JsonPropertyName("flgEnviarComprobante")]
        [SwaggerSchema("Flag que indica si se le enviará el comprobante al usuario")]
        public bool FlgEnviarComprobante { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("idCliente")]
        [SwaggerSchema("Identificador del Cliente.")]
        public int? IdCliente { get; set; }

        [JsonPropertyName("notaAdicional")]
        [SwaggerSchema("Nota Adicional")]
        public string NotaAdicional { get; set; }

        [JsonPropertyName("fechaRegistroCotizacion")]
        [SwaggerSchema("Feha registro de la venta")]
        public DateTime FechaRegistroCotizacion { get; set; }

        [JsonPropertyName("fechaVencimientoCotizacion")]
        [SwaggerSchema("Feha vencimiento de la venta")]
        public DateTime FechaVencimientoCotizacion { get; set; }

        [JsonPropertyName("lstDetalleCotizacion")]
        [SwaggerSchema("Detalle de la Cotizacion.")]
        public List<RegistrarDetalleCotizacionRequest> LstDetalleCotizacion { get; set; }
    }
}
