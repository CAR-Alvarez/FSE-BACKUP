using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
   public class CoordinadorDeProyectos
    {

        public List<Models.Proyecto> ObtenerListaDeProyectos() {

            AccesoADatos.GestorDeProyectos GestorDeProyectos = new AccesoADatos.GestorDeProyectos();
            return GestorDeProyectos.ObtenerTodosLosProyectos();
        }

        public String ObtenerNombreDeProyecto(int IdProyecto)
        {

            AccesoADatos.GestorDeProyectos GestorDeProyectos = new AccesoADatos.GestorDeProyectos();

            return GestorDeProyectos.ObtenerNombreDelProyecto(IdProyecto);
        }

    }
}
