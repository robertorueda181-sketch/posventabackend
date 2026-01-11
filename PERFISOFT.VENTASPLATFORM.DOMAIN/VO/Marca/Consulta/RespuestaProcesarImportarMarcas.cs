
namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Consulta
{
    public class RespuestaProcesarImportarMarcas
    {
        public bool SuccessArchivo { get; set; }

        public byte[] ArchivoValidado { get; set; }

        public List<RespuestaImportarListaMarcas> LstMarcasResultado { get; set; }
    }
}
