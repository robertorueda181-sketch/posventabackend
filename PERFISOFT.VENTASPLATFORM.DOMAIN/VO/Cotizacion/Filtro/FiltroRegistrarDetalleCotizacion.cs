namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro
{
    public class FiltroRegistrarDetalleCotizacion
    {

        public string DestinationTimeZoneIdRegistro { get; set; }

        public int IdCotizacion { get; set; }

        public int IdProducto { get; set; }

        public string UrlFotoProducto { get; set; }

        public string NombreProducto { get; set; }

        public string ColorProducto { get; set; }

        public string NombreCategoria { get; set; }

        public string ColorCategoria { get; set; }

        public string NombreMarca { get; set; }

        public string ColorMarca { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioCompra { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal PrecioTotal { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
