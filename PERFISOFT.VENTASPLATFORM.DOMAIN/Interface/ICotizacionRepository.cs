using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Interface
{
    public interface ICotizacionRepository
    {
        Task<decimal> SelectTotalCotizacionAsync(DateTime? fechaInicio, DateTime? fechaFin);

        Task<decimal> SelectTotalCotizacionAnuladasAsync(DateTime? fechaInicio, DateTime? fechaFin);

        Task<Cotizacion?> SelectByIdAsync(int idCotizacion);

        Task<IList<ConsultaCotizacionByFilter>> SelectAllByFilterAsync(FiltroObtenerCotizacion filtro);

        Task<List<Cotizacion>> SelectActivasAssync(string timezone);

        Task<Cotizacion> InsertAsync(Cotizacion cotizacion);

        Task UpdateAsync(Cotizacion cotizacion);

        Task UpdateAsync(List<Cotizacion> cotizacion);
    }
}
