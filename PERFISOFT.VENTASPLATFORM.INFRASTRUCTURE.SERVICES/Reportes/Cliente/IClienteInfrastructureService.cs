using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Filtro;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.Reportes.Cliente
{
    public interface IClienteInfrastructureService
    {
        Task<byte[]> GenerarPlantillaImportarClientesAsync();

        Task<RespuestaProcesarImportarClientes> ProcesarImporteClientesAsync(FiltroProcesarImportarClientes filtro, string destinationTimeZoneId);

    }
}
