using PERFISOFT.VENTASPLATFORM.SEEDWORK.DOMAIN;

namespace PERFISOFT.VENTASPLATFORM.DOMAIN.Entities
{
    public class Cotizacion : Entity
    {
        public int ID { get; set; }

        public int ID_USUARIO { get; set; }

        public int? ID_CLIENTE { get; set; }

        public string NUMERO_COTIZACION { get; set; }

        public DateTime FECHA_COTIZACION { get; set; }

        public string NOTA_ADICIONAL { get; set; }

        public decimal PRECIO_TOTAL { get; set; }

        public bool CONVERTIDO_VENTA { get; set; }

        public int? ID_VENTA { get; set; }

        public string CODIGO_ESTADO { get; set; }

        #region AUDITORIA

        public bool ESTADO { get; set; }

        public DateTime FECHA_VENCIMIENTO { get; set; }

        public DateTime FECHA_REGISTRO { get; set; }

        public DateTime? FECHA_ACTUALIZACION { get; set; }

        public DateTime? FECHA_ANULACION { get; set; }

        public string ID_COMPROBANTECOTIZACION { get; set; }

        public string URLCOMPROBANTECOTIZACION { get; set; }

        #endregion


        #region RELATIONSHIP

        public virtual Usuario USUARIO { get; set; }

        public virtual Cliente CLIENTE { get; set; }

        public virtual List<DetalleCotizacion> DETALLECOTIZACION { get; set; }


        #endregion


    }
}
