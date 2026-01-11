using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class VentaAnalisisUsuariosAgrupadosDTO
    {
        [JsonPropertyName("nombreUsuario")]
        [SwaggerSchema("Nombre del usuario")]
        public string NombreUsuario { get; set; }

        [JsonPropertyName("colorUsuario")]
        [SwaggerSchema("Color del Usuario")]
        public string ColorUsuario { get; set; }

        [JsonPropertyName("fechaVenta")]
        [SwaggerSchema("Fecha de la venta")]
        public DateTime FechaVentaAgrupada { get; set; }

        [JsonPropertyName("montoTotal")]
        [SwaggerSchema("Suma total de las ventas agrupados por el Usuario")]
        public decimal MontoTotal { get; set; }

        [JsonPropertyName("datosVentas")]
        [SwaggerSchema("Datos de la venta")]
        public List<VentasAnalisisAgrupadosUsuariosDTO> Datos { get; set; }
    }
}
