using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cliente.Response
{
    public class RespuestaImportarListaClientesDTO
    {
        [Display(Order = 0)]
        [JsonPropertyName("successCliente")]
        [SwaggerSchema("Indica si la importación del cliente fue exitosa")]
        public bool SuccessCliente { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("idTipoDocumento")]
        [SwaggerSchema("Identificador del tipo de documento")]
        public int IdTipoDocumento { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("tipoDocumento")]
        [SwaggerSchema("Tipo de documento del cliente")]
        public string TipoDocumento { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("numeroDocumento")]
        [SwaggerSchema("Número del documento de identidad del cliente")]
        public string NumeroDocumento { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("nombres")]
        [SwaggerSchema("Nombres del cliente")]
        public string Nombres { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("apellidos")]
        [SwaggerSchema("Apellidos del cliente")]
        public string Apellidos { get; set; }

        [Display(Order = 5)]
        [JsonPropertyName("idGenero")]
        [SwaggerSchema("Identificador del género del cliente")]
        public int IdGenero { get; set; }

        [JsonPropertyName("genero")]
        [SwaggerSchema("Género del cliente")]
        public string Genero { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("correoElectronico")]
        [SwaggerSchema("Correo electrónico del cliente")]
        public string CorreoElectronico { get; set; }

        [Display(Order = 7)]
        [JsonPropertyName("celular")]
        [SwaggerSchema("Número de celular del cliente")]
        public string? Celular { get; set; }

        [Display(Order = 8)]
        [JsonPropertyName("direccion")]
        [SwaggerSchema("Dirección del cliente")]
        public string? Direccion { get; set; }

        [Display(Order = 15)]
        [JsonPropertyName("mensajeValidacion")]
        [SwaggerSchema("Mensaje de validación del cliente importado")]
        public string? MensajeValidacion { get; set; }

        [Display(Order = 12)]
        [JsonPropertyName("fechaRegistro")]
        [SwaggerSchema("Fecha en que se registró el cliente")]
        public DateTime FechaRegistro { get; set; }

    }
}
