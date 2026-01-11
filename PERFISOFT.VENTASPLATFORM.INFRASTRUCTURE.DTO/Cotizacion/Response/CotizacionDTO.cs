using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response
{
    public class CotizacionDTO
    {
        [Display(Order = 0)]
        [JsonPropertyName("idCotizacion")]
        [SwaggerSchema("Identificador de la cotizacion")]
        public int IdCotizacion { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("numeroCotizacion")]
        [SwaggerSchema("Número de Cotizacion")]
        public string NumeroCotizacion { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("nombreCliente")]
        [SwaggerSchema("Cliente a que se le hizo la cotizacion")]
        public string NombreCliente { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("correoCliente")]
        [SwaggerSchema("Correo Cliente a que se le hizo la cotizacion")]
        public string CorreoCliente { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("correoUsuario")]
        [SwaggerSchema("Correo Usuario que realizó la cotizacion")]
        public string CorreoUsuario { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("fechaCotizacion")]
        [SwaggerSchema("Fecha de cotizacion")]
        public DateTime FechaCotizacion { get; set; }

        [Display(Order = 5)]
        [JsonPropertyName("fechaVencimiento")]
        [SwaggerSchema("Fecha de vencimiento de la cotización")]
        public DateTime FechaVencimiento { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("totalCotizacion")]
        [SwaggerSchema("Monto total de la cotizacion")]
        public decimal TotalCotizacion { get; set; }

        [Display(Order = 7)]
        [JsonPropertyName("estado")]
        [SwaggerSchema("Flag que indica si la venta se encuentra anulada o no")]
        public bool Estado { get; set; }

        [Display(Order = 8)]
        [JsonPropertyName("codEstado")]
        [SwaggerSchema("Codigo estado de la Cotizacion")]
        public string CodEstado { get; set; }

        [Display(Order = 9)]
        [JsonPropertyName("descripcionEstado")]
        [SwaggerSchema("Descripción estado de la Cotizacion")]
        public string DescripcionEstado { get; set; }

        [Display(Order = 10)]
        [JsonPropertyName("urlComprobante")]    
        [SwaggerSchema("Url del Comprobante")]
        public string UrlComprobante { get; set; }
    }
}
