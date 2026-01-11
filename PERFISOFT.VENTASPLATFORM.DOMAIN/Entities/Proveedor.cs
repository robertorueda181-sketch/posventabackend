using PERFISOFT.VENTASPLATFORM.SEEDWORK.DOMAIN;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Entities
{
    public class Proveedor : Entity
    {
        public int ID { get; set; }

        public string NUMERO_DOCUMENTO { get; set; }

        public string RAZON_SOCIAL { get; set; }

        public string NOMBRE_COMERCIAL { get; set; }

        public string? CORREO_ELECTRONICO { get; set; }

        public string? CELULAR { get; set; }

        public string? DIRECCION { get; set; }

        public string ID_FOTO { get; set; }

        public string URLLOGO { get; set; }

        public bool ACTIVO { get; set; }

        public bool ESTADO { get; set; }

        public string? MOTIVO_ANULACION { get; set; }

        public DateTime FECHA_REGISTRO { get; set; }

        public DateTime? FECHA_ACTUALIZACION { get; set; }

        public DateTime? FECHA_ANULACION { get; set; }


        #region RELATIONSHIP


        #endregion

    }
}
