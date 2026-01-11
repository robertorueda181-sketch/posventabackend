using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Reponse
{
    public class ProveedorDTO
    {

        [Display(Order = 0)]
        [JsonPropertyName("id")]
        [SwaggerSchema("Identificador del proveedor")]
        public int Id { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("idTipoDocumento")]
        [SwaggerSchema("Identificador del tipo del documento del proveedor")]
        public int Id_Tipo_Documento { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("numeroDocumento")]
        [SwaggerSchema("Número de documento del proveedor")]
        public string Numero_Documento { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("razonSocial")]
        [SwaggerSchema("Razon social del proveedor.")]
        public string Razon_Social { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("nombreComercial")]
        [SwaggerSchema("Nombres del comercial.")]
        public string Nombre_Comercial { get; set; }

        [Display(Order = 5)]
        [JsonPropertyName("correoElectronico")]
        [SwaggerSchema("Correo electrónico del proveedor.")]
        public string Correo_Electronico { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("celular")]
        [SwaggerSchema("Celular del proveedor.")]
        public string Celular { get; set; }

        [Display(Order = 7)]
        [JsonPropertyName("direccion")]
        [SwaggerSchema("Dirección del proveedor.")]
        public string Direccion { get; set; }

        [Display(Order = 8)]
        [JsonPropertyName("urlLogo")]
        [SwaggerSchema("Url logo del proveedor")]
        public string UrlLogo { get; set; }

        [Display(Order = 9)]
        [JsonPropertyName("activo")]
        [SwaggerSchema("Flag que indica si se va a activar o desactivar.")]
        public bool Activo { get; set; }

        [Display(Order = 10)]
        [JsonPropertyName("Estado")]
        [SwaggerSchema("Etado del proveedor.")]
        public bool Estado { get; set; }

        [Display(Order = 11)]
        [JsonPropertyName("fechaRegistro")]
        [SwaggerSchema("Fecha de registro del Proveedor.")]
        public DateTime Fecha_Registro { get; set; }

        [Display(Order = 12)]
        [JsonPropertyName("fechaActualizacion")]
        [SwaggerSchema("Última Fecha de modificación del Proveedor.")]
        public DateTime? Fecha_Actualizacion { get; set; }
    }
}
