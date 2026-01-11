using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro
{
    public class FiltroGenerarComprobanteCotizacion
    {
        public Negocio InformacionNegocio { get; set; }

        public Entities.Cliente InformacionCliente { get; set; }

        public Entities.Cotizacion Cotizacion { get; set; }

        public List<DetalleCotizacion> LstDetalleCotizacion { get; set; }

    }
}
