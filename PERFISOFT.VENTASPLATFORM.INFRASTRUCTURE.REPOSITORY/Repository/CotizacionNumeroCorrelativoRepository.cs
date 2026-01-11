using Microsoft.EntityFrameworkCore;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Context;
using PERFISOFT.VENTASPLATFORM.SEEDWORK;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Repository
{
    public class CotizacionNumeroCorrelativoRepository : BaseRepository, ICotizacionNumeroCorrelativoRepository
    {
        private VentasPlatformContext _context;
        public CotizacionNumeroCorrelativoRepository(VentasPlatformContext context) : base(context)
        {
            _context = context;
        }
        public async Task<CotizacionNumeroCorrelativo> SelectNextCorrelativoAsync(string serie)
        {
            return await All<CotizacionNumeroCorrelativo>()
                .AsNoTracking()
                .Where(c => c.SERIE == serie)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateCorrelativoAsync(string serie)
        {
            var correlativo = await All<CotizacionNumeroCorrelativo>()
                .AsNoTracking()
                .Where(c => c.SERIE == serie)
                .FirstOrDefaultAsync();

            correlativo.NUMERO += Numeracion.Uno;

            await base.UpdateAsync(correlativo);
        }
    }
}
