using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class VentasAnalisisAgrupadosUsuariosDTO
    {
        [JsonPropertyName("fechaVenta")]
        [SwaggerSchema("Fecha de la venta")]
        public DateTime FechaVenta { get; set; }

        [JsonPropertyName("montoVentaTotal")]
        [SwaggerSchema("Valor total de la venta")]
        public decimal MontoVentaTotal { get; set; }
    }
}
