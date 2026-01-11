using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Venta.Response.Reporte.Usuario
{
    public class EvolucionVentasUsuariosFechaDTO
    {
        [JsonPropertyName("nombreUsuario")]
        [SwaggerSchema("Nombre del Usuario")]
        public string NombreUsuario { get; set; }

        [JsonPropertyName("colorUsuario")]
        [SwaggerSchema("Color del Usuario")]
        public string ColorUsuario { get; set; }

        [JsonPropertyName("datosVentasAgrupados")]
        [SwaggerSchema("Datos de la venta")]
        public List<VentasAnalisisAgrupadosUsuariosDTO> DatosVentasAgrupados { get; set; }
    }
}
