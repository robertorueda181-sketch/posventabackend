namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Consulta
{
    public class RespuestaProcesarImportarClientes
    {
        public bool SuccessArchivo { get; set; }

        public byte[] ArchivoValidado { get; set; }

        public List<RespuestaImportarListaClientes> LstClientesResultado { get; set; }
    }
}
