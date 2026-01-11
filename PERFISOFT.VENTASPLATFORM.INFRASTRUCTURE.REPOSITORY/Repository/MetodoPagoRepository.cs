using Microsoft.EntityFrameworkCore;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Context;
using PERFISOFT.VENTASPLATFORM.SEEDWORK;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Repository
{
    public class MetodoPagoRepository : BaseRepository, IMetodoPagoRepository
    {
        private VentasPlatformContext _context;
        public MetodoPagoRepository(VentasPlatformContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<MetodoPago>> SelectAllByNameAsync(string nombre)
        {
            return await All<MetodoPago>()
                .AsNoTracking()
                .Where(i => i.ESTADO == Flags.Habilitado)
                .Where(i => string.IsNullOrEmpty(nombre) || i.NOMBRE.Contains(nombre))
                .OrderBy(i => i.ORDEN)
                .ThenByDescending(i => i.FECHA_REGISTRO)
                .ToListAsync();
        }
        public async Task<List<MetodoPago>> SelectAllForComboBoxAsync()
        {
            return await All<MetodoPago>()
                .AsNoTracking()
                .Where(i => i.ESTADO == Flags.Habilitado)
                .OrderBy(i => i.ORDEN)
                .ThenByDescending(i => i.FECHA_REGISTRO)
                .Select(x => new MetodoPago()
                {
                    ID = x.ID,
                    NOMBRE = x.NOMBRE,
                    COLOR = x.COLOR,
                })
                .ToListAsync();
        }
        public async Task<MetodoPago?> SelectByIdAsync(int idMetodoPago)
        {
            return await All<MetodoPago>()
                .AsNoTracking()
                .Where(u => u.ID == idMetodoPago && u.ESTADO == Flags.Habilitado)
                .FirstOrDefaultAsync();
        }
        public async Task<MetodoPago> InsertAsync(MetodoPago metodoPago)
        {
            await base.InsertAsync(metodoPago);
            await _context.SaveChangesAsync();
            return metodoPago;
        }

        public async Task<MetodoPago> UpdateAsync(MetodoPago metodoPago)
        {
            await base.UpdateAsync(metodoPago);
            await _context.SaveChangesAsync();
            return metodoPago;
        }

        public async Task UpdateActivoAsync(int idMetodoPago, bool flgActivo)
        {
            await _context.MetodoPago.Where(x => x.ID == idMetodoPago).ExecuteUpdateAsync(u => u.SetProperty(e => e.ACTIVO, flgActivo));
        }

    }
}
