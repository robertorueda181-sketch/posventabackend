using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request
{
    public class RegistrarProveedorRequest
    {
        [JsonPropertyName("destinationTimeZoneIdRegistro")]
        [SwaggerSchema("Localización del registro")]
        public string DestinationTimeZoneIdRegistro { get; set; }

        [JsonPropertyName("idUsuario")]
        [SwaggerSchema("Identificador del Usuario.")]
        public Guid IdUsuarioGuid { get; set; }

        [JsonPropertyName("numeroDocumento")]
        [SwaggerSchema("Número de documento del proveedor")]
        public string NumeroDocumento { get; set; }

        [JsonPropertyName("razonSocial")]
        [SwaggerSchema("Razon social del proveedor.")]
        public string RazonSocial { get; set; }

        [JsonPropertyName("nombreComercial")]
        [SwaggerSchema("Nombre del comercial.")]
        public string NombreComercial { get; set; }

        [JsonPropertyName("correoElectronico")]
        [SwaggerSchema("Correo electrónico del proveedor.")]
        public string CorreoElectronico { get; set; }

        [JsonPropertyName("celular")]
        [SwaggerSchema("Celular del proveedor.")]
        public string Celular { get; set; }

        [JsonPropertyName("direccion")]
        [SwaggerSchema("Dirección del proveedor.")]
        public string Direccion { get; set; }

        [JsonPropertyName("activo")]
        [SwaggerSchema("Flag que indica si se va a activar o desactivar.")]
        public bool Activo { get; set; }

        [JsonPropertyName("nombreArchivo")]
        [SwaggerSchema("Nombre del archivo de la foto.")]
        public string NombreArchivo { get; set; }

        [JsonPropertyName("fotoBase64")]
        [SwaggerSchema("Foto del producto.")]
        public string FotoBase64 { get; set; }

        [JsonIgnore]
        public string IdFoto { get; set; }

        [JsonIgnore]
        public string UrlLogo { get; set; }
    }
}
