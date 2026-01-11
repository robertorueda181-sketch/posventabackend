using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Request;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Cotizacion.Response;
using PERFISOFT.VENTASPLATFORM.INFRASTRUCTURE.DTO.Usuario.Response;

namespace PERFISOFT.VENTASPLATFORM.APPLICATION.Interface
{
    public interface ICotizacionService
    {
        Task<IList<CotizacionDTO>> GetAllByFilterAsync(ObtenerCotizacionRequest request);

        Task<ResponseDTO> UpdateVencidasAsync(ObtenerCotizacionesVencidasRequest request);

        Task<IList<UsuarioDTO>> GetAllUsuariosAsync();

        Task<ResponseDTO> InsertAsync(RegistrarCotizacionRequest request);

        Task<ResponseDTO> AnulaAsync(AnularCotizacionRequest request);
    }
}
