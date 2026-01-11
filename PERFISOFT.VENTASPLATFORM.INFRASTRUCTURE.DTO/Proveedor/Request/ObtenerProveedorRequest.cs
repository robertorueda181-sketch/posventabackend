using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request
{
    public class ObtenerProveedorRequest
    {
        [JsonPropertyName("destinationTimeZoneId")]
        public string DestinationTimeZoneId { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuario { get; set; }

        [JsonPropertyName("numeroDocumento")]
        [SwaggerSchema("Número de documento del proveedor")]
        public string NumeroDocumento { get; set; }

        [JsonPropertyName("nombreComercial")]
        [SwaggerSchema("Nombres del proveedor.")]
        public string NombreComercial { get; set; }

        [JsonPropertyName("razonSocial")]
        [SwaggerSchema("Razon social del proveedor.")]
        public string RazonSocial { get; set; }

        [JsonPropertyName("celular")]
        [SwaggerSchema("Celular del proveedor.")]
        public string Celular { get; set; }

        [JsonPropertyName("direccion")]
        [SwaggerSchema("Dirección del proveedor.")]
        public string Direccion { get; set; }

        [JsonPropertyName("correoElectronico")]
        [SwaggerSchema("Correo electrónico.")]
        public string CorreoElectronico { get; set; }

        [JsonPropertyName("fechaRegistroInicio")]
        [SwaggerSchema("Feha inicio del registro del producto")]
        public DateTime? FechaRegistroInicio { get; set; }

        [JsonPropertyName("fechaRegistroFin")]
        [SwaggerSchema("Feha fin del registro del producto")]
        public DateTime? FechaRegistroFin { get; set; }
    }
}
