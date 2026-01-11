using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Filtro;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Filtro;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Marcas
{
    public interface IMarcasInfrastructureService
    {
        Task<byte[]> GenerarReportePorMarcasAsync(FiltroReportePorMarcas filtro);

        Task<byte[]> GenerarPlantillaImportarMarcaAsync();

        Task<RespuestaProcesarImportarMarcas> ProcesarImporteMarcasAsync(FiltroProcesarImportarMarcas filtro, string destinationTimeZoneId);
    }
}
