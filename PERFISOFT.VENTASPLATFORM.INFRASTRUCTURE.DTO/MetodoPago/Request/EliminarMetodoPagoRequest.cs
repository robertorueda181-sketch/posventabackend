using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;


namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request
{
    public class EliminarMetodoPagoRequest
    {
        [JsonPropertyName("destinationTimeZoneIdActualizacion")]
        [SwaggerSchema("Localización de la actualización")]
        public string DestinationTimeZoneIdActualizacion { get; set; }

        [JsonPropertyName("id")]
        [SwaggerSchema("Identificador del metodo de pago.")]
        public int Id { get; set; }

        [JsonPropertyName("motivoAnulacion")]
        [SwaggerSchema("Motivo anulación de anulacion del metodo de pago")]
        public string MotivoAnulacion { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }
    }
}
