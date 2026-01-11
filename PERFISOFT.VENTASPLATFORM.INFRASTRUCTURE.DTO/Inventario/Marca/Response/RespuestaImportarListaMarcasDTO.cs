using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Inventario.Marca.Response
{
    public class RespuestaImportarListaMarcasDTO
    {
        [Display(Order = 0)]
        [JsonPropertyName("successMarca")]
        [SwaggerSchema("Indica si la importación de la marca fue exitosa")]
        public bool SuccessMarca { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("idMarca")]
        [SwaggerSchema("Identificador de la marca")]
        public int IdMarca { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("nombre")]
        [SwaggerSchema("Nombres de la marca")]
        public string Nombre { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("descripcion")]
        [SwaggerSchema("Descripcion de la Marca")]
        public string Descripcion { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("color")]
        [SwaggerSchema("Color de la Marca")]
        public string Color { get; set; }

        [Display(Order = 5)]
        [JsonPropertyName("orden")]
        [SwaggerSchema("Orden de la Marca")]
        public int Orden { get; set; }

        [Display(Order = 15)]
        [JsonPropertyName("mensajeValidacion")]
        [SwaggerSchema("Mensaje de validación de la marca importada")]
        public string? MensajeValidacion { get; set; }

        [Display(Order = 12)]
        [JsonPropertyName("fechaRegistro")]
        [SwaggerSchema("Fecha en que se registró de la marca")]
        public DateTime FechaRegistro { get; set; }

    }
}
