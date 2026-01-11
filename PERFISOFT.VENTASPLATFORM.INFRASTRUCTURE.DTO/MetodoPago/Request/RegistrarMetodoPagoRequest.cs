using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request
{
    public class RegistrarMetodoPagoRequest
    {
        [JsonPropertyName("destinationTimeZoneIdRegistro")]
        [SwaggerSchema("Localización del registro")]
        public string DestinationTimeZoneIdRegistro { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("nombre")]
        [SwaggerSchema("Nombre del metodo de pago.")]
        public string Nombre { get; set; }

        [JsonPropertyName("descripcion")]
        [SwaggerSchema("Descripción del metodo de pago")]
        public string Descripcion { get; set; }

        [JsonPropertyName("color")]
        [SwaggerSchema("Color del metodo de pago")]
        public string Color { get; set; }

        [JsonPropertyName("Orden")]
        [SwaggerSchema("Orden del metodo de pago")]
        public int Orden { get; set; }
    }
}
