using Microsoft.EntityFrameworkCore;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.Interface;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Consulta;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Venta.Filtro;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Context;
using PERFISOFT.VENTASPLATFORM.SEEDWORK;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.REPOSITORY.Repository
{
    public class DetalleCotizacionRepository : BaseRepository, IDetalleCotizacionRepository
    {
        public DetalleCotizacionRepository(VentasPlatformContext context) : base(context)
        {
        }

        public async Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionProductoReporte filtro)
        {
            return await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(v => v.ESTADO == Flags.Habilitado
                    && v.ACTIVO == Flags.Activado
                    && v.COTIZACION.ESTADO == Flags.Habilitado)
                //&& v.VENTA.ACTIVO == Flags.Activado)
                .Where(v => !filtro.FechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= filtro.FechaVentaInicio)
                .Where(v => !filtro.FechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= filtro.FechaVentaFin)
                .Where(v => filtro.LstProductos == null || filtro.LstProductos.Length == Numeracion.Cero || filtro.LstProductos.Contains(v.PRODUCTO.ID))
                .OrderBy(v => v.FECHA_REGISTRO)
                .Include(v => v.PRODUCTO.CATEGORIA)
                .Include(v => v.PRODUCTO.MARCA)
                .ToListAsync();
        }

        public async Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionCategoriaReporte filtro)
        {
            return await All<DetalleCotizacion>()
                .AsNoTracking()
                            .Where(v => v.ESTADO == Flags.Habilitado
                    && v.ACTIVO == Flags.Activado
                    && v.COTIZACION.ESTADO == Flags.Habilitado)
                //&& v.VENTA.ACTIVO == Flags.Activado)
                .Where(v => !filtro.FechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= filtro.FechaVentaInicio)
                .Where(v => !filtro.FechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= filtro.FechaVentaFin)
                .Where(v => filtro.LstCategorias == null || filtro.LstCategorias.Length == Numeracion.Cero || filtro.LstCategorias.Contains(v.PRODUCTO.CATEGORIA.ID))
                .OrderBy(v => v.FECHA_REGISTRO)
                .Include(v => v.PRODUCTO.CATEGORIA)
                .Include(v => v.PRODUCTO.MARCA)
                .ToListAsync();
        }

        public async Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroDetalleCotizacionMarcaReporte filtro)
        {
            return await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(v => v.ESTADO == Flags.Habilitado
                    && v.ACTIVO == Flags.Activado
                    && v.COTIZACION.ESTADO == Flags.Habilitado)
                //&& v.COTIZACION.ACTIVO == Flags.Activado)
                .Where(v => !filtro.FechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= filtro.FechaVentaInicio)
                .Where(v => !filtro.FechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= filtro.FechaVentaFin)
                .Where(v => filtro.LstMarcas == null || filtro.LstMarcas.Length == Numeracion.Cero || filtro.LstMarcas.Contains(v.PRODUCTO.MARCA.ID))
                .OrderBy(v => v.FECHA_REGISTRO)
                .Include(v => v.PRODUCTO.CATEGORIA)
                .Include(v => v.PRODUCTO.MARCA)
                .ToListAsync();
        }

        public async Task<List<DetalleCotizacion>> SelectAllForReportsByFilterAsync(FiltroResumenReporte filtro)
        {
            return await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(v => v.ESTADO == Flags.Habilitado
                    && v.ACTIVO == Flags.Activado
                    && v.COTIZACION.ESTADO == Flags.Habilitado)
                //&& v.COTIZACION.ACTIVO == Flags.Activado)
                .Where(v => !filtro.FechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= filtro.FechaVentaInicio)
                .Where(v => !filtro.FechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= filtro.FechaVentaFin)
                .OrderBy(v => v.FECHA_REGISTRO)
                .Include(v => v.PRODUCTO.CATEGORIA)
                .Include(v => v.PRODUCTO.MARCA)
                .ToListAsync();
        }

        public async Task<IList<ConsultaDetalleCotizacionByIdCotizacion>> SelectDetalleAsync(int idCotizacion)
            {
            var query = await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(p => p.ID_COTIZACION == idCotizacion)
                .OrderByDescending(p => p.ACTIVO)
                .ThenByDescending(p => p.FECHA_REGISTRO)
            .Select(p => new ConsultaDetalleCotizacionByIdCotizacion
            {
                IdProducto = p.ID_PRODUCTO,
                NombreProducto = p.NOMBRE_PRODUCTO,
                ColorProducto = p.COLOR_PRODUCTO,
                NombreCategoria = p.NOMBRE_CATEGORIA,
                ColorCategoria = p.COLOR_CATEGORIA,
                NombreMarca = p.NOMBRE_MARCA,
                ColorMarca = p.COLOR_MARCA,
                Cantidad = p.CANTIDAD,
                PrecioProducto = p.PRECIO_UNITARIO,
                PrecioTotal = p.PRECIO_TOTAL,
                UrlFotoProducto = p.URLFOTO_PRODUCTO,
            }).ToListAsync();
            return query;
        }

        public async Task<List<ConsultaTotalCategorias>> SelectCategoriasTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstCategorias)
        {
            var totalCategoriaQuery = await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(
                    v => (!fechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= fechaVentaInicio)
                    && (!fechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= fechaVentaFin)
                    && v.ACTIVO == Flags.Activado
                    && v.ESTADO == Flags.Habilitado
                    && v.COTIZACION.ESTADO == Flags.Habilitado
                    //&& v.COTIZACION.ACTIVO == Flags.Activado
                    && (lstCategorias.Length == Numeracion.Cero || lstCategorias.Contains(v.PRODUCTO.CATEGORIA.ID)))
                .GroupBy(i => new { i.NOMBRE_CATEGORIA, i.COLOR_CATEGORIA })
                .Select(i => new ConsultaTotalCategorias()
                {
                    NombreCategoria = i.Key.NOMBRE_CATEGORIA,
                    ColorCategoria = i.Key.COLOR_CATEGORIA,
                    TotalVenta = i.Sum(x => x.PRECIO_TOTAL)
                }).ToListAsync();

            return totalCategoriaQuery;
        }

        public async Task<List<ConsultaTotalMarcas>> SelectMarcasTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstMarcas)
        {
            var totalMarcasQuery = await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(
                    v => (!fechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= fechaVentaInicio)
                    && (!fechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= fechaVentaFin)
                    && v.ESTADO == Flags.Habilitado
                    && v.ACTIVO == Flags.Activado
                    && v.COTIZACION.ESTADO == Flags.Habilitado
                    && (lstMarcas.Length == Numeracion.Cero || lstMarcas.Contains(v.PRODUCTO.MARCA.ID))
                    )
                .GroupBy(i => new { i.NOMBRE_MARCA, i.COLOR_MARCA })
                .Select(i => new ConsultaTotalMarcas()
                {
                    NombreMarca = i.Key.NOMBRE_MARCA,
                    ColorMarca = i.Key.COLOR_MARCA,
                    TotalVenta = i.Sum(x => x.PRECIO_TOTAL)
                }).ToListAsync();

            return totalMarcasQuery;
        }

        public async Task<List<ConsultaTotalProductos>> SelectProductosTotalsByDateAsync(DateTime? fechaVentaInicio, DateTime? fechaVentaFin, int[] lstProductos)
        {
            var totalProductosQuery = await All<DetalleCotizacion>()
                .AsNoTracking()
                .Where(
                v => (!fechaVentaInicio.HasValue || v.FECHA_REGISTRO.Date >= fechaVentaInicio)
                && (!fechaVentaFin.HasValue || v.FECHA_REGISTRO.Date <= fechaVentaFin)
                && v.ESTADO == Flags.Habilitado
                && v.ACTIVO == Flags.Activado
                && v.COTIZACION.ESTADO == Flags.Habilitado
                && (lstProductos.Length == Numeracion.Cero || lstProductos.Contains(v.PRODUCTO.ID)))
                .GroupBy(i => new { i.NOMBRE_PRODUCTO, i.COLOR_PRODUCTO })
                .Select(i => new ConsultaTotalProductos()
                {
                    NombreProducto = i.Key.NOMBRE_PRODUCTO,
                    ColorProducto = i.Key.COLOR_PRODUCTO,
                    TotalVenta = i.Sum(x => x.PRECIO_TOTAL)
                }).ToListAsync();

            return totalProductosQuery;
        }

        public async Task<List<DetalleCotizacion>> InsertAsync(List<DetalleCotizacion> detalleCotizacion)
        {
            await base.InsertAsync(detalleCotizacion);
            return detalleCotizacion;
        }
    }
}
