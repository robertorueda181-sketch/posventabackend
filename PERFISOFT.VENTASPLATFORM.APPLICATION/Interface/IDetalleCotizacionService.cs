using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Interface
{
    public interface IDetalleCotizacionService
    {
        Task<IList<DetalleCotizacionDTO>> GetDetalleAsync(ObtenerDetalleCotizacionRequest request);
    }
}
