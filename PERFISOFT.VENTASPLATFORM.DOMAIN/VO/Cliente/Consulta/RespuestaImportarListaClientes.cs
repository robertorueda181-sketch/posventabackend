namespace PERFISOFT.VENTASPLATFORM.DOMAIN.VO.Cliente.Consulta
{
    public class RespuestaImportarListaClientes
    {
        public bool SuccessCliente { get; set; }

        public int IdTipoDocumento { get; set; }

        public string TipoDocumento { get; set; }

        public string NumeroDocumento { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public int IdGenero { get; set; }

        public string Genero { get; set; }

        public string CorreosElectronico { get; set; }

        public string Celular { get; set; }

        public string Direccion { get; set; }

        public string MensajeValidacion { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
