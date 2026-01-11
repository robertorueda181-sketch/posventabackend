using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class VentasUsuariosTopDiezDTO
    {
        [JsonPropertyName("colores")]
        [SwaggerSchema("Colores de los usuarios")]
        public string[] Color { get; set; }

        [JsonPropertyName("usuarios")]
        [SwaggerSchema("Lista de Usuarios")]
        public string[] Usuarios { get; set; }

        [JsonPropertyName("totalMontos")]
        [SwaggerSchema("Monto total de los usuarios")]
        public decimal[] TotalMontos { get; set; }
    }
}
