using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeMatrizDeDesiciones
    {
        public int AsignacionAutomaticaPorZona(Models.Tiquete ElTiquete) 
        {
            try
            {
                AccesoADatos.GestorDeMatrizDeAsignacion ElGestorDeMatriz = new AccesoADatos.GestorDeMatrizDeAsignacion();
                int IdUsuario = 0;
                Models.MatrizDeAsignaciones.MatrizDeAsignaciones LaMatriz = new Models.MatrizDeAsignaciones.MatrizDeAsignaciones();
                List<Models.MatrizDeAsignaciones.MatrizDeAsignaciones> LaMatrizDeAsignaciones = ElGestorDeMatriz.ObtenerMatrizDeDesicionPorZona(int.Parse(ElTiquete.LugarDeAtencion));
                foreach (var item in LaMatrizDeAsignaciones)
                {
                    if (item.PrioridadDeAsignacion == 1)
                    {
                        return item.IdZona;
                    }
                }
                return IdUsuario;
            }catch (Exception Error)
            {
                return 0;
            }
        }
    }
}
