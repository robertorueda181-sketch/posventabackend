using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request
{
    public class ActualizarMetodoPagoRequest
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

        [JsonPropertyName("nombre")]
        [SwaggerSchema("Nombre del metodo de pago.")]
        public string Nombre { get; set; }

        [JsonPropertyName("descripcion")]
        [SwaggerSchema("Descripción del metodo de pago")]
        public string Descripcion { get; set; }

        [JsonPropertyName("color")]
        [SwaggerSchema("Color del metodo de pago")]
        public string Color { get; set; }

        [JsonPropertyName("orden")]
        [SwaggerSchema("Orden del metodo de pago")]
        public int Orden { get; set; }

        [JsonPropertyName("activo")]
        [SwaggerSchema("Flag que indica si el metodo de pago se encuentra activo")]
        public bool Activo { get; set; }
    }
}
