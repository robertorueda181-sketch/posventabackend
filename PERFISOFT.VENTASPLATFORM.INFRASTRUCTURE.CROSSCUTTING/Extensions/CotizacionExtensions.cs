using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.COMMON.Structure;

namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.CROSSCUTTING.Extensions
{
    public static class CotizacionExtensions
    {
        public static string GetDescriptionByCode(this string cod)
        {
            return cod switch
            {
                Parametros.CodigoCotizacion.ACTIVA => "Activa",
                Parametros.CodigoCotizacion.CONVERTIDA => "Convertida",
                Parametros.CodigoCotizacion.ANULADA => "Anulada",
                Parametros.CodigoCotizacion.VENCIDA => "Vencida",
                _ => "Desconocido"
            };
        }
    }
}
