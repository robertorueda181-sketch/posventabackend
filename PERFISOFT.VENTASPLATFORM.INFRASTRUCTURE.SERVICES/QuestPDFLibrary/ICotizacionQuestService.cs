using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cotizacion.Filtro;


namespace PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.SERVICES.QuestPDFLibrary
{
    public interface ICotizacionQuestService
    {
        Task<(string FileName, string Base64File)> GenerarComprobanteAsync(FiltroGenerarComprobanteCotizacion filtro);
    }
}
