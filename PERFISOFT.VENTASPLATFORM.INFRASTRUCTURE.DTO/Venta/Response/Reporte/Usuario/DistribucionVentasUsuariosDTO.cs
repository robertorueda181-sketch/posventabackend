using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class DistribucionVentasUsuariosDTO
    {
        [JsonPropertyName("coloresUsuarios")]
        [SwaggerSchema("Lista de los usuarios con ventas registradas")]
        public string[] ColoresUsuarios { get; set; }

        [JsonPropertyName("nombreUsuarios")]
        [SwaggerSchema("Lista de los usuarios con ventas registradas")]
        public string[] NombreUsuarios { get; set; }

        [JsonPropertyName("totalVentasUsuarios")]
        [SwaggerSchema("Lista de los usuarios totales")]
        public decimal[] TotalVentasUsuarios { get; set; }
    }
}
