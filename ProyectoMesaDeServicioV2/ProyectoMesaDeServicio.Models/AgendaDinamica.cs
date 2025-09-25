using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class AgendaDinamica
    {
        public String CODIGO_COMPANIA { get; set; }
        public int? NUMERO_ORDEN { get; set; }
        public DateTime FECHA_ORDEN { get; set; }
        public DateTime FECHA_INICIO_PREVISTA { get; set; }
        public DateTime FECHA_COMPROMISO { get; set; }
        public int? CODIGO_CLIENTE { get; set; }
        public String NOMBRE_CLIENTE { get; set; }
        public String CODIGO_LUGAR_SERVICIO { get; set; }
        public String DESCRIPCION_LUGAR_SERVICIO { get; set; }
        public String TIPO_ORDEN { get; set; }
        public String DESCRIPCION_TIPO_ORDEN { get; set; }
        public String CODIGO_SERVICIO { get; set; }
        public String DESCRIPCION_SERVICIO { get; set; }
        public String CODIGO_ESTADO { get; set; }
        public String DESCRIPCION_ESTADO { get; set; }
        public String COD_ESTRUCTURA_ORG { get; set; }
        public String NUMERO_ORDEN_COMPRA { get; set; }
        public int? CODIGO_VENDEDOR { get; set; }
        public String DESCRIPCION_VENDEDOR { get; set; }
        public String DESCRIPCION_SOLICITANTE { get; set; }
        public String DESCRIPCION_OBSERVACIONES { get; set; }
        public String DESCRIPCION_EQUIPO { get; set; }
        public int? NUM_CONTRATO { get; set; }
        public int? CODIGO_TECNICO { get; set; }
        public string BIN_CIERRE_TECNICO { get; set; }
        public string DESCRIPCION_DIRECCION { get; set; }
        public List<Tecnico> Tecnicos { get; set; }
        public List<EstructuraOrganizacional> EstructurasOrganizacionales { get; set; }

        public class Tecnico
        {
            public String CODIGO_COMPANIA { get; set; }
            public int? CODIGO_TECNICO { get; set; }
            public String DESCRIPCION_TECNICO { get; set; }
            public String DESCRIPCION_ALIAS { get; set; }
        }


        public class EstructuraOrganizacional
        {
            public String CODIGO_COMPANIA { get; set; }
            public String CODIGO_ESTRUCTURA_ORG { get; set; }
            public String DESCRIPCION_ESTRUCTURA_ORG { get; set; }
        }



    }
}
