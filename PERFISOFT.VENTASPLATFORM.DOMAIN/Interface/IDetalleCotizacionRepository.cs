using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Filtro;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Interface
{
    public interface IDetalleCotizacionRepository
    {
        Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionProductoReporte filtro);

        Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionCategoriaReporte filtro);

        Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionMarcaReporte filtro);

        Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroResumenReporte filtro);

        Task<List<ConsultaTotalCategorias>> SelectCategoriasTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstCategorias);

        Task<List<ConsultaTotalMarcas>> SelectMarcasTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstMarcas);

        Task<List<ConsultaTotalProductos>> SelectProductosTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstProductos);

        Task<IList<ConsultaDetalleCotizacionByIdCotizacion>> SelectDetalleAsync(int idCotizacion);

        Task<List<DetalleCotizacion>> InsertAsync(List<DetalleCotizacion> detalleCotizacion);
    }
}
