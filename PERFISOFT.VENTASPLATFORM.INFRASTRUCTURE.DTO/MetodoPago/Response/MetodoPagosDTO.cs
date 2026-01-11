using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Response
{
    public class MetodoPagosDTO
    {
        [Display(Order = 0)]
        [JsonPropertyName("id")]
        [SwaggerSchema("Identificador del metodo de pago")]
        public int Id { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("nombre")]
        [SwaggerSchema("Nombre del metodo de dago")]
        public string Nombre { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("descripcion")]
        [SwaggerSchema("Descripcion del metodo de pago")]
        public string Descripcion { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("color")]
        [SwaggerSchema("Color del metodo de pago")]
        public string Color { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("orden")]
        [SwaggerSchema("Orden del metodo de pago")]
        public int Orden { get; set; }


        [Display(Order = 5)]
        [JsonPropertyName("fechaRegistro")]
        [SwaggerSchema("Fecha de registro del metodo de pago")]
        public DateTime Fecha_Registro { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("fechaActualizacion")]
        [SwaggerSchema("Última Fecha de modificación del metodo de pago.")]
        public DateTime? Fecha_Actualizacion { get; set; }

        [Display(Order = 7)]
        [JsonPropertyName("activo")]
        [SwaggerSchema("Flag que indica si la marca se encuentra activo.")]
        public bool Activo { get; set; }
    }
}
