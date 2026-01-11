using PERFISOFT.VENTASPLATFORM.DOMAIN.Entities;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Filtro
{
    public class FiltroProcesarImportarClientes
    {
        public HashSet<string> NumerosDocumentos { get; set; }

        public HashSet<string> CorreosElectronicos { get; set; }

        public List<TipoDocumento> LstTipoDocumento { get; set; }

        public List<Genero> LstGenero { get; set; }

        public byte[] Archivo { get; set; }
    }
}
