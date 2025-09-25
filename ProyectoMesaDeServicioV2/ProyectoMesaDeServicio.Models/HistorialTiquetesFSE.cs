using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class HistorialTiquetesFSE
    {
        public string Id_Usuario { get; set; }
        public string Tiquete { get; set; }
        public string Caso_Externo { get; set; }
        public string Fecha_Registro { get; set; }
        
        public string Duracion_Tiquete { get; set; }
        public string Detalle { get; set; }
        public string Tipo_Peticion { get; set; }
        public string Titulo { get; set; }
       

    }
}
