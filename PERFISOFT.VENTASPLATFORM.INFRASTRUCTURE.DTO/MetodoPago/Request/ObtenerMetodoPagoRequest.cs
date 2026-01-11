using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;


namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request
{
    public class ObtenerMetodoPagoRequest
    {
        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuario { get; set; }

        [JsonPropertyName("nombre")]
        [SwaggerSchema("Nombre del metodo de pago")]
        public string Nombre { get; set; }
    }
}
