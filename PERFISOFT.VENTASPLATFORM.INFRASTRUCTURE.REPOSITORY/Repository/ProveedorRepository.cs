using Microsoft.EntityFrameworkCore;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Proveedor.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Context;
using PERFISOFT.VENTASPLATFORM.SEEDWORK;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Repository
{
    public class ProveedorRepository : BaseRepository, IProveedorRepository
    {
        private VentasPlatformContext _context;

        public ProveedorRepository(VentasPlatformContext context) : base(context)
        {
            _context = context;
        }

        public async Task<int> CountByFechaRegistroAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            return await All<Proveedor>()
                .AsNoTracking()
                .Where(p => p.ESTADO == Flags.Habilitado)
                .Where(p => !fechaInicio.HasValue || p.FECHA_REGISTRO.Date >= fechaInicio)
                .Where(p => !fechaFin.HasValue || p.FECHA_REGISTRO.Date <= fechaFin)
                .CountAsync();
        }

        public async Task<List<Proveedor>> SelectAllByFilterAsync(FiltroConsultaProveedor filtro)
        {
            return await All<Proveedor>()
                .AsNoTracking()
                .Where(p => p.ESTADO == Flags.Habilitado
                )
                .Where(p => string.IsNullOrEmpty(filtro.NUMERO_DOCUMENTO) || p.NUMERO_DOCUMENTO.Contains(filtro.NUMERO_DOCUMENTO))
                .Where(p => string.IsNullOrEmpty(filtro.NOMBRECOMERCIAL) || p.NOMBRE_COMERCIAL.Contains(filtro.NOMBRECOMERCIAL))
                .Where(p => string.IsNullOrEmpty(filtro.RAZONSOCIAL) || p.RAZON_SOCIAL.Contains(filtro.RAZONSOCIAL))
                .Where(p => string.IsNullOrEmpty(filtro.CELULAR) || p.CELULAR.Contains(filtro.CELULAR))
                .Where(p => string.IsNullOrEmpty(filtro.DIRECCION) || p.DIRECCION.Contains(filtro.DIRECCION))
                .Where(p => string.IsNullOrEmpty(filtro.CORREO_ELECTRONICO) || p.CORREO_ELECTRONICO.Contains(filtro.CORREO_ELECTRONICO))
                .Where(p => !filtro.FECHA_REGISTRO_INICIO.HasValue || p.FECHA_REGISTRO.Date >= filtro.FECHA_REGISTRO_INICIO)
                .Where(p => !filtro.FECHA_REGISTRO_FIN.HasValue || p.FECHA_REGISTRO.Date <= filtro.FECHA_REGISTRO_FIN)
                .OrderByDescending(p => p.ACTIVO)
                .ThenByDescending(p => p.FECHA_REGISTRO)
                .ToListAsync();
        }

        public async Task<Proveedor?> SelectByIdAsync(int idProveedor)
        {
            return await All<Proveedor>()
                .AsNoTracking()
                .Where(u => u.ID == idProveedor
                     && u.ESTADO == Flags.Habilitado
                )
                .FirstOrDefaultAsync();
        }

        public async Task<Proveedor> SelectByNumDocumentoCorreoAsync(string parametro)
        {
            return await All<Proveedor>()
                .AsNoTracking()
                .Where(c => c.ESTADO == Flags.Habilitado)
                .Where(c => string.IsNullOrEmpty(parametro.Trim()) ||
                            c.NUMERO_DOCUMENTO.Contains(parametro.Trim()) ||
                            c.CORREO_ELECTRONICO.Contains(parametro.Trim()) ||
                            c.RAZON_SOCIAL.Contains(parametro.Trim()))
                .OrderByDescending(p => p.ACTIVO)
                .ThenByDescending(p => p.FECHA_REGISTRO)
                .FirstOrDefaultAsync();
        }

        public async Task<Proveedor> InsertAsync(Proveedor proveedor)
        {
            await base.InsertAsync(proveedor);
            await _context.SaveChangesAsync();
            return proveedor;
        }
        public async Task<Proveedor> UpdateAsync(Proveedor proveedor)
        {
            await base.UpdateAsync(proveedor);
            await _context.SaveChangesAsync();
            return proveedor;
        }

        public async Task UpdateActivoAsync(int idProveedor, bool flgActivo)
        {
            await _context.Proveedor.Where(x => x.ID == idProveedor).ExecuteUpdateAsync(u => u.SetProperty(e => e.ACTIVO, flgActivo));
        }

        public async Task<bool> ExistCorreoAsync(string correo)
        {
            return await All<Proveedor>()
                         .AsNoTracking()
                         .AnyAsync(c => c.CORREO_ELECTRONICO == correo && c.ESTADO);
        }

        public async Task<bool> ExistNumeroDocumentoAsync(string numeroDocumento)
        {
            return await All<Proveedor>()
                         .AsNoTracking()
                         .AnyAsync(c => c.NUMERO_DOCUMENTO == numeroDocumento && c.ESTADO);
        }
    }
}
