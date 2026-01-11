using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.MetodoPago.Response;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Interface
{
    public interface IMetodoPagoService
    {
        Task<IList<MetodoPagosDTO>> GetAllByFilterAsync(ObtenerMetodoPagoRequest request);

        Task<IList<MetodoPagosDTO>> GetAllForComboBoxAsync();

        Task<ResponseDTO> InsertAsync(RegistrarMetodoPagoRequest request);

        Task<ResponseDTO> UpdateAsync(ActualizarMetodoPagoRequest request);

        Task<ResponseDTO> UpdateActivoAsync(ActualizarActivoMetodoPagoRequest request);

        Task<ResponseDTO> DeleteAsync(EliminarMetodoPagoRequest request);
    }
}
