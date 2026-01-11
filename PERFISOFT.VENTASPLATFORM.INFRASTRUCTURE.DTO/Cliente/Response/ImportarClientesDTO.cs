using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cliente.Response
{
    public class ImportarClientesDTO
    {
        [Display(Order = 0)]
        [SwaggerSchema("Flag que indica que la transacción es correcta.")]
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [Display(Order = 1)]
        [SwaggerSchema("Flag que indica que indica si la validación del archivo es correcta")]
        [JsonPropertyName("successArchivo")]
        public bool SuccessArchivo { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("archivoValidado")]
        [SwaggerSchema("Identificador del producto")]
        public byte[] ArchivoValidado { get; set; }

        [Display(Order = 3)]
        [SwaggerSchema("Código de error que identifica si es una advertencia o un error")]
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [Display(Order = 4)]
        [SwaggerSchema("Título de mensaje de error o validación de la transacción")]
        [JsonPropertyName("titleMessage")]
        public string TitleMessage { get; set; }

        [Display(Order = 5)]
        [SwaggerSchema("Mensaje de error o validación de la transacción")]
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("lstClientes")]
        [SwaggerSchema("Lista de clientes con su resultado")]
        public List<RespuestaImportarListaClientesDTO> LstClientesResultado { get; set; }
    }
}
