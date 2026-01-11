using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Reponse;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Proveedor.Request;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Interface
{
    public interface IProveedorService
    {
        Task<IList<ProveedorDTO>> GetAllByFilterAsync(ObtenerProveedorRequest request);

        Task<ResponseDTO> InsertProveedorAsync(RegistrarProveedorRequest request);

        Task<ResponseDTO> ExistCorreoAsync(ExistCorreoProveedorRequest request);

        Task<ProveedorDTO> GetByNumDocumentoCorreoAsync(ObtenerProveedorPorNumDocumentoCorreoRequest request);

        Task<ResponseDTO> ExistNumeroDocumentoAsync(ExistNumeroDocumentoProveedorRequest request);

        Task<ResponseDTO> UpdateAsync(ActualizarProveedorRequest request);

        Task<ResponseDTO> UpdateActivoAsync(ActualizarActivoProveedorRequest request);

        Task<ResponseDTO> DeleteAsync(EliminarProveedorRequest request);

    }
}
