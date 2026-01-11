namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Filtro
{
    public class FiltroProcesarImportarMarcas
    {
        public HashSet<string> Nombres { get; set; }
        public byte[] Archivo { get; set; }
        public List<string> NombresMarcas { get; set; } = new();
    }
}
