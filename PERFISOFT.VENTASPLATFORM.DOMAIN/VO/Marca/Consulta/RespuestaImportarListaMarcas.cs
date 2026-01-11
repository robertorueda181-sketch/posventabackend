namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Marca.Consulta
{
    public class RespuestaImportarListaMarcas
    {
        public bool SuccessMarca { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string Color { get; set; }

        public int Orden { get; set; }

        public string MensajeValidacion { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
