using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response
{
    public class DetalleCotizacionDTO
    {

        [Display(Order = 0)]
        [JsonPropertyName("urlFotoProducto")]
        [SwaggerSchema("Url de la foto del producto")]
        public string UrlFotoProducto { get; set; }

        [Display(Order = 1)]
        [JsonPropertyName("nombreProducto")]
        [SwaggerSchema("Nombre del producto")]
        public string NombreProducto { get; set; }

        [Display(Order = 2)]
        [JsonPropertyName("colorProducto")]
        [SwaggerSchema("Color de la categoría del producto")]
        public string ColorProducto { get; set; }

        [Display(Order = 3)]
        [JsonPropertyName("nombreCategoria")]
        [SwaggerSchema("Nombre de la categoría del producto")]
        public string NombreCategoria { get; set; }

        [Display(Order = 4)]
        [JsonPropertyName("colorCategoria")]
        [SwaggerSchema("Color de la categoría del producto")]
        public string ColorCategoria { get; set; }

        [Display(Order = 5)]
        [JsonPropertyName("nombreMarca")]
        [SwaggerSchema("Nombre de la marca del producto")]
        public string NombreMarca { get; set; }

        [Display(Order = 6)]
        [JsonPropertyName("colorMarca")]
        [SwaggerSchema("Color de la marca del producto")]
        public string ColorMarca { get; set; }

        [Display(Order = 7)]
        [JsonPropertyName("precioProducto")]
        [SwaggerSchema("Precio venta del producto.")]
        public decimal PrecioProducto { get; set; }

        [Display(Order = 8)]
        [JsonPropertyName("cantidad")]
        [SwaggerSchema("Cantidad del producto")]
        public int Cantidad { get; set; }

        [Display(Order = 9)]
        [JsonPropertyName("precioTotal")]
        [SwaggerSchema("Precio total del producto.")]
        public decimal PrecioTotal { get; set; }
    }
}
