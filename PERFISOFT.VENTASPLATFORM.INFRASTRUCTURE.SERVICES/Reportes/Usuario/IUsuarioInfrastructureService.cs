using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Filtro;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Usuario
{
    public interface IUsuarioInfrastructureService
    {
        Task<byte[]> GenerarReportePorProductosAsync(FiltroReportePorUsuarios filtro);
    }
}
