using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Reporteria
{
    public class Reporte_Kilometraje
    {
        public String Estructura { get; set; }
        public String Tecnico { get; set; }
        public String OT { get; set; }
        public String Cliente { get; set; }
        public String Objetivo { get; set; }
        public String Lugar_Destino { get; set; }
        public DateTime Fecha_Hora_Partida { get; set; }
        public String Tiempo_Duracion_HHMM { get; set; }
        public String Tipo_Transporte { get; set; }
        public String Transporte { get; set; }
        public double Km_Inicial { get; set; }
        public double Km_Final { get; set; }
        public double Km_Real { get; set; }
        public double Monto { get; set; }

    }
}
