using Microsoft.EntityFrameworkCore;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Context;
using PERFISOFT.VENTASPLATFORM.SEEDWORK;
using System.Data;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Repository
{
    public class CotizacionRepository : BaseRepository, ICotizacionRepository
    {
        private VentasPlatformContext _context;

        public CotizacionRepository(VentasPlatformContext context) : base(context)
        {
            _context = context;
        }

        public async Task<decimal> SelectTotalCotizacionAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            return await All<Cotizacion>()
                .AsNoTracking()
                .Where(p => p.ESTADO == Flags.Habilitado)
                .Where(p => p.ESTADO == Flags.Activado)
                .Where(p => !fechaInicio.HasValue || p.FECHA_COTIZACION.Date >= fechaInicio.Value.Date)
                .Where(p => !fechaFin.HasValue || p.FECHA_COTIZACION.Date <= fechaFin.Value.Date)
                .SumAsync(p => (decimal?)p.PRECIO_TOTAL) ?? 0m;
        }

        public async Task<decimal> SelectTotalCotizacionAnuladasAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            return await All<Cotizacion>()
                .AsNoTracking()
                .Where(p => p.ESTADO == Flags.Desactivado)
                .Where(p => !fechaInicio.HasValue || p.FECHA_COTIZACION.Date >= fechaInicio.Value.Date)
                .Where(p => !fechaFin.HasValue || p.FECHA_COTIZACION.Date <= fechaFin.Value.Date)
                .SumAsync(p => (decimal?)p.PRECIO_TOTAL) ?? 0m;
        }

        public async Task<Cotizacion?> SelectByIdAsync(int idCotizacion)
        {
            return await All<Cotizacion>()
                .AsNoTracking()
                .Where(u => u.ID == idCotizacion
                     && u.ESTADO == Flags.Habilitado
                )
                .FirstOrDefaultAsync();
        }
        public async Task<List<Cotizacion>> SelectActivasAssync(string timezone)
        {
            var fechaCliente = DateTime.UtcNow.ConvertDateTimeClient(timezone);

            return await All<Cotizacion>()
                .AsNoTracking()
                .Where(c => c.CODIGO_ESTADO == Parametros.CodigoCotizacion.ACTIVA
                         && c.FECHA_VENCIMIENTO < fechaCliente)
                .ToListAsync();
        }

        public async Task<IList<ConsultaCotizacionByFilter>> SelectAllByFilterAsync(FiltroObtenerCotizacion filtro)
        {
            return await All<Cotizacion>()
                .AsNoTracking()
                .Where(p => string.IsNullOrEmpty(filtro.NumeroCotizacion) || p.NUMERO_COTIZACION.Contains(filtro.NumeroCotizacion))
                .Where(p => !filtro.FechaCotizacionInicio.HasValue || p.FECHA_COTIZACION.Date >= filtro.FechaCotizacionInicio)
                .Where(p => !filtro.FechaCotizacionFin.HasValue || p.FECHA_VENCIMIENTO.Date <= filtro.FechaCotizacionFin)
                .Where(p => !filtro.MontoCotizacionInicio.HasValue || p.PRECIO_TOTAL >= filtro.MontoCotizacionFin)
                .Where(p => !filtro.MontoCotizacionFin.HasValue || p.PRECIO_TOTAL <= filtro.MontoCotizacionFin)
                .Where(p => filtro.LstUsuario == null || filtro.LstUsuario.Length == Numeracion.Cero || filtro.LstUsuario.Contains(p.USUARIO.CORREO_ELECTRONICO))
                .OrderByDescending(p => p.FECHA_REGISTRO)
            .Select(p => new ConsultaCotizacionByFilter
            {
                IdCotizacion = p.ID,
                NumeroCotizacion = p.NUMERO_COTIZACION,
                NombreCliente = $"{p.CLIENTE.NOMBRES} {p.CLIENTE.APELLIDOS}",
                CorreoCliente = p.CLIENTE.CORREO_ELECTRONICO,
                CorreoUsuario = p.USUARIO.CORREO_ELECTRONICO,
                FechaCotizacion = p.FECHA_COTIZACION,
                FechaVencimiento = p.FECHA_VENCIMIENTO,
                TotalCotizacion = p.PRECIO_TOTAL,
                UrlComprobante = p.URLCOMPROBANTECOTIZACION,
                CodEstado = p.CODIGO_ESTADO,
                Estado = p.ESTADO
            }).ToListAsync();
        }

        public async Task<Cotizacion> InsertAsync(Cotizacion cotizacion)
        {
            await base.InsertAsync(cotizacion);
            await _context.SaveChangesAsync();

            return await _context.Cotizacion
                .Include(v => v.CLIENTE)
                .FirstOrDefaultAsync(v => v.ID == cotizacion.ID);
        }

        public async Task UpdateAsync(Cotizacion cotizacion)
        {
            await base.UpdateAsync(cotizacion);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(List<Cotizacion> cotizacion)
        {
            await base.UpdateAsync(cotizacion);
            await _context.SaveChangesAsync();
        }
    }
}
