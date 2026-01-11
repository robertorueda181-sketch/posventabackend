using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Interface
{
    public interface IMetodoPagoRepository
    {
        Task<List<MetodoPago>> SelectAllByNameAsync(string nombre);

        Task<List<MetodoPago>> SelectAllForComboBoxAsync();

        Task<MetodoPago?> SelectByIdAsync(int idMetodoPago);

        Task<MetodoPago> InsertAsync(MetodoPago metodoPago);

        Task<MetodoPago> UpdateAsync(MetodoPago metodoPago);

        Task UpdateActivoAsync(int idMetodoPago, bool flgActivo);
    }
}
