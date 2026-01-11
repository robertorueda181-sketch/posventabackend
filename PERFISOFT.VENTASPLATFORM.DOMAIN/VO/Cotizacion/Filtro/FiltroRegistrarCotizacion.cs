namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro
{
    public class FiltroRegistrarCotizacion
    {
        public int IdUsuario { get; set; }

        public int? IdCliente { get; set; }

        public string NumeroCotizacion { get; set; }

        public decimal PrecioTotal { get; set; }

        public DateTime FechaCotizacion { get; set; }

        public bool ConvertirVenta { get; set; }

        public string NotaAdicional { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        public DateTime FechaVencimiento { get; set; }
    }
}
