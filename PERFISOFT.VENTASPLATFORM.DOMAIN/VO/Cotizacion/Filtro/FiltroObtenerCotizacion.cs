namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro
{
    public class FiltroObtenerCotizacion
    {
        public string[] LstUsuario { get; set; }

        public string NumeroCotizacion { get; set; }

        public DateTime? FechaCotizacionInicio { get; set; }

        public DateTime? FechaCotizacionFin { get; set; }

        public decimal? MontoCotizacionInicio { get; set; }

        public decimal? MontoCotizacionFin { get; set; }
    }
}
