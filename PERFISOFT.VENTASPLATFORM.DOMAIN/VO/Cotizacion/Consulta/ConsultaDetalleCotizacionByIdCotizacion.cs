namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta
{
    public class ConsultaDetalleCotizacionByIdCotizacion
    {
        public int IdProducto { get; set; }

        public string UrlFotoProducto { get; set; }

        public string NombreProducto { get; set; }

        public string ColorProducto { get; set; }

        public string NombreCategoria { get; set; }

        public string ColorCategoria { get; set; }

        public string NombreMarca { get; set; }

        public string ColorMarca { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioProducto { get; set; }

        public decimal PrecioTotal { get; set; }
    }
}
