namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro
{
    public class FiltroDetalleCotizacionProductoReporte
    {
        public int[] LstProductos { get; set; }

        public DateTime? FechaVentaInicio { get; set; }

        public DateTime? FechaVentaFin { get; set; }
    }
}
