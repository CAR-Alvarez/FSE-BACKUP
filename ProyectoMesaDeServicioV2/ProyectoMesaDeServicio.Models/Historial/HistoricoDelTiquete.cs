using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Historial
{
   public class HistoricoDelTiquete
    {
        public int Id { get; set; }
        public int IdAccion { get; set; }
        public int IdUsuario { get; set; }
        public int IdTabla { get; set; }
        public int IdIObjeto { get; set; }
        public String ValorActual { get; set; }
        public String ValorAnterior { get; set; }
        public DateTime FechaRegistro { get; set; }
        public double Valor { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
    }

    public class HistoricoDelInventario
    {
        public int Id { get; set; }
        public String Accion { get; set; }
        public int IdUsuario { get; set; }
        public int IdIObjeto { get; set; }
        public String ValorActual { get; set; }
        public String ValorAnterior { get; set; }
        public DateTime FechaRegistro { get; set; }
        public String Siga { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }

    }
}
