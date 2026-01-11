namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Consulta
{
    public class ConsultaCotizacionByFilter
    {
        public int IdCotizacion { get; set; }

        public string NumeroCotizacion { get; set; }

        public string? NombreCliente { get; set; }

        public string? CorreoCliente { get; set; }

        public string? CorreoUsuario { get; set; }

        public DateTime FechaCotizacion { get; set; }

        public DateTime FechaVencimiento { get; set; }

        public decimal TotalCotizacion { get; set; }

        public string UrlComprobante { get; set; }

        public string CodEstado { get; set; }

        public bool Estado { get; set; }
          
    }
}
