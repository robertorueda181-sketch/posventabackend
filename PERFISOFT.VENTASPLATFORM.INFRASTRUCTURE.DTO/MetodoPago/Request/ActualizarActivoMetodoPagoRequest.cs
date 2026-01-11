using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request
{
    public class ActualizarActivoMetodoPagoRequest
    {
        [JsonPropertyName("destinationTimeZoneIdActualizacion")]
        [SwaggerSchema("Localización de la actualización")]
        public string DestinationTimeZoneIdActualizacion { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("id")]
        [SwaggerSchema("Identificador del metodo de pago")]
        public int Id { get; set; }

        [JsonPropertyName("activo")]
        [SwaggerSchema("Flag que indica si se va a activar o desactivar.")]
        public bool Activo { get; set; }
    }
}
