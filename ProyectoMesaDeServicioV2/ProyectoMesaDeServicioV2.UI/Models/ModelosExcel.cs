using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoMesaDeServicioV2.UI.Models
{
    public class ModeloTiqueteExcel
    {

        public int NUMERO_TIQUETE { get; set; }

        public String NUMERO_CASO { get; set; }

        public String CODIGO_CLIENTE { get; set; }

        public String NOMBRE_CLIENTE { get; set; }

        public String NOMBRE_CONTACTO { get; set; }

        public String APELLIDO_CONTACTO { get; set; }

        public String TITULO { get; set; }

        public String TIPO_PETICION { get; set; }

        public String TIPO_SERVICIO { get; set; }

        public String DETALLE_TIQUETE { get; set; }

        public String PRIORIDAD { get; set; }

        public String ACTIVO { get; set; }

        public String SERIE_EQUIPO { get; set; }

        public String MODELO { get; set; }

        public String DESCRIPCION_EQUIPO { get; set; }

        public String MARCA { get; set; }

        public String COLA { get; set; }

        public String TECNICO_LIDER { get; set; }

        public String ESTADO { get; set; }

        public String TIEMPO_SLA { get; set; }

        public String FECHA_REGISTRO { get; set; }

        public String HORA_REGISTRO { get; set; }

        public String FECHA_ACTUAL { get; set; }

        public String HORA_ACTUAL { get; set; }

        public String TIEMPO_TRANSCURRIDO { get; set; }

        public String CUMPLIMIENTO_SLA { get; set; }
        public String OBSERVACION { get; set; }
        public String ESTADO_ASIGNACION { get; set; }
    }

    public class ModeloTiqueteExcelTerminado
    {

        public int NUMERO_TIQUETE { get; set; }

        public String NUMERO_CASO { get; set; }

        public String CODIGO_CLIENTE { get; set; }

        public String NOMBRE_CLIENTE { get; set; }

        public String NOMBRE_CONTACTO { get; set; }

        public String APELLIDO_CONTACTO { get; set; }

        public String TITULO { get; set; }

        public String TIPO_PETICION { get; set; }

        public String TIPO_SERVICIO { get; set; }

        public String PRIORIDAD { get; set; }

        public String ACTIVO { get; set; }

        public String SERIE_EQUIPO { get; set; }

        public String MODELO { get; set; }
        public String MARCA { get; set; }

        public String COLA { get; set; }

        public String TECNICO_LIDER { get; set; }

        public String ESTADO { get; set; }

        public String TIEMPO_SLA { get; set; }

        public String FECHA_REGISTRO { get; set; }

        public String HORA_REGISTRO { get; set; }

        public String FECHA_TERMINADO { get; set; }

        public String HORA_TERMINADO { get; set; }

        public String TIEMPO_TRANSCURRIDO { get; set; }

    }

    public class ModeloTiqueteCerradoExcel
    {

        public int NUMERO_TIQUETE { get; set; }

        public String NUMERO_CASO { get; set; }

        public String CODIGO_CLIENTE { get; set; }

        public String NOMBRE_CLIENTE { get; set; }

        public String NOMBRE_CONTACTO { get; set; }

        public String APELLIDO_CONTACTO { get; set; }

        public String TITULO { get; set; }
        public String DETALLE_TIQUETE { get; set; }

        public String TIPO_PETICION { get; set; }

        public String TIPO_SERVICIO { get; set; }

        public String PRIORIDAD { get; set; }

        public String ACTIVO { get; set; }

        public String SERIE_EQUIPO { get; set; }

        public String MODELO { get; set; }
        public String MARCA { get; set; }
        public String DESCRIPCION_EQUIPO { get; set; }

        public String COLA { get; set; }

        public String TECNICO_LIDER { get; set; }

        public String ESTADO { get; set; }
        public String DETALLE_CIERRE { get; set; }
        public String TIEMPO_SLA { get; set; }

        public String FECHA_REGISTRO { get; set; }

        public String HORA_REGISTRO { get; set; }
        public String FECHA_CIERRE { get; set; }

        public String HORA_CIERRE { get; set; }

        public String TIEMPO_TRANSCURRIDO { get; set; }

        public String CUMPLIMIENTO_SLA { get; set; }

        public String FECHA_ACTUAL { get; set; }

        public String HORA_ACTUAL { get; set; }

        public int LINEA_CONECTIVIDAD { get; set; }
        public String OBSERVACION { get; set; }
        public String ESTADO_ASIGNACION { get; set; }
        public String Fecha_Terminado { get; set; }
    }

    public class ModelosSolicitudesInternoExcel
    {
        public int ID { get; set; }
        public int CONSECUTIVO { get; set; }
        public int NUM_TIQUETE { get; set; }
        public String TITULO { get; set; }
        public String CONSULTOR { get; set; }
        public String TIPO_SOLICITUD { get; set; }
        public String TIPO_PREVENTA { get; set; }
        public String FECHA_REGISTRO { get; set; }
        public String FECHA_CORPORATIVA { get; set; }
        public String FECHA_CLIENTE { get; set; }
        public String ESTADO { get; set; }
    }
    public class ModeloExcelHistoricoVistaInventarios
    {
        public int ID { get; set; }
       
        public int ID_Inventario { get; set; }
       
        public String Accion { get; set; }
  
        public String NombreDeUsuario { get; set; }
      
        public String ValorAnterior { get; set; }
      
        public String ValorActual { get; set; }
       
        public DateTime FechaRegistro { get; set; }
    
        public String Serie { get; set; }
      
        public String Activo { get; set; }
    }
}