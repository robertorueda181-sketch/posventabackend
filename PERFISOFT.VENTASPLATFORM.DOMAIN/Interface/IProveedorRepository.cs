using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;
using PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Proveedor.Filtro;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Interface
{
    public interface IProveedorRepository
    {
        Task<int> CountByFechaRegistroAsync(DateTime? fechaInicio, DateTime? fechaFin);

        Task<List<Proveedor>> SelectAllByFilterAsync(FiltroConsultaProveedor filtro);

        Task<Proveedor?> SelectByIdAsync(int idProveedor);

        Task<Proveedor> InsertAsync(Proveedor proveedor);

        Task<Proveedor> UpdateAsync(Proveedor proveedor);

        Task<bool> ExistCorreoAsync(string correo);

        Task<bool> ExistNumeroDocumentoAsync(string numeroDocumento);

        Task UpdateActivoAsync(int idProveedor, bool flgActivo);

        Task<Proveedor> SelectByNumDocumentoCorreoAsync(string parametro);
    }
}
