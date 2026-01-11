using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request
{
    public class ActualizarProveedorRequest
    {
        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("id")]
        [SwaggerSchema("Identificador del proveedor")]
        public int Id { get; set; }

        [JsonPropertyName("destinationTimeZoneIdActualizacion")]
        [SwaggerSchema("Localización de la actualización")]
        public string DestinationTimeZoneIdActualizacion { get; set; }

        [JsonPropertyName("razonSocial")]
        [SwaggerSchema("Nombres del proveedor.")]
        public string Razon_Social { get; set; }

        [JsonPropertyName("nombreComercial")]
        [SwaggerSchema("Nombres del proveedor.")]
        public string Nombre_Comercial { get; set; }

        [JsonPropertyName("celular")]
        [SwaggerSchema("Celular del proveedor.")]
        public string Celular { get; set; }

        [JsonPropertyName("direccion")]
        [SwaggerSchema("Dirección del proveedor.")]
        public string Direccion { get; set; }

        [JsonPropertyName("nombreArchivo")]
        [SwaggerSchema("Nombre del archivo de la foto.")]
        public string NombreArchivo { get; set; }

        [JsonPropertyName("foto")]
        [SwaggerSchema("Foto del proveedor.")]
        public string Foto { get; set; }
    }
}
