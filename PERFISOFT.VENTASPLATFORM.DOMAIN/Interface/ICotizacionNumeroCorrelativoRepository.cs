using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Interface
{
    public interface ICotizacionNumeroCorrelativoRepository
    {
        Task<CotizacionNumeroCorrelativo> SelectNextCorrelativoAsync(string serie);
        Task UpdateCorrelativoAsync(string serie);
    }
}
