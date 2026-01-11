using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class VentaAnalisisUsuariosDTO
    {
        [JsonPropertyName("lstEvolucionVentasUsuarioFecha")]
        [SwaggerSchema("Evolución de las ventas por usuarios y fechas")]
        public List<EvolucionVentasUsuariosFechaDTO> LstEvolucionVentasUsuarioFecha { get; set; }

        [JsonPropertyName("evolucionVentasFecha")]
        [SwaggerSchema("Evolucion de las ventas por fechas")]
        public EvolucionVentasFechaDTO EvolucionVentasFecha { get; set; }

        [JsonPropertyName("distribucionVentasUsuario")]
        [SwaggerSchema("Montos de los Usuarios de ventas con su porcentaje")]
        public DistribucionVentasUsuariosDTO DistribucionVentasUsuario { get; set; }

        [JsonPropertyName("topDiezUsuariosVentas")]
        [SwaggerSchema("Los 10 Usuarios con más ventas segun la fecha filtrada")]
        public VentasUsuariosTopDiezDTO TopDiezUsuariosVentas { get; set; }
    }
}
