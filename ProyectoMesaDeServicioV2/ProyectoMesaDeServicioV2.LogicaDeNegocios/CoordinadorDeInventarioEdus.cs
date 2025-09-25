using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeInventarioEdus
    {
        public List<Models.Inventario.InventarioEdusVistaApi> ConsultarEquipoSerieAPI(String valor)
        {
            try
            {
                AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();
                List<Models.Inventario.InventarioEdusVistaApi> ElInventario = ElGestor.ConsultarEquipoSerieAPI(valor);
                return ElInventario;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public Models.Inventario.InventarioEdusVistaApi ObtenerDetallesDelEquipoAPI(int idEquipo)
        {

            Models.Inventario.InventarioEdusVistaApi ElEquipo = new Models.Inventario.InventarioEdusVistaApi();
            AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();

            ElEquipo = ElGestor.ObtenerDetallesDelEquipoAPI(idEquipo);

            return ElEquipo;
        }

        public String AgregarEquipoApi(Models.Inventario.InventarioEdus ElNuevoEquipo)
        {
            AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();
            ElNuevoEquipo.Estado = (int)EstadosDelEquipoEdus.Registrado;
            return ElGestor.AgregarEquipoNuevoApi(ElNuevoEquipo);
        }

        public String AgregarReeemplazoEquipoApi(Models.Inventario.ReemplazoEquipo ElReemplazo)
        {
            AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();
            ElReemplazo.Estado = (int)EstadosDelReemplazo.Registrada;
            return ElGestor.AgregarReemplazoEquipoApi(ElReemplazo);
        }

        public String AgregarBitacora(Models.Inventario.BitacoraEquipo ElEquipo)
        {
            AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();
            ElEquipo.Estado = (int)EstadoDeBitacoraEquipo.Registrado;
            return ElGestor.AgregarBitacoraEquipo(ElEquipo);
        }

        public String ModificarSerieEquiposSalienteApi(Models.Inventario.InventarioEdus ElEquipo)
        {
            AccesoADatos.GestorDeInventarioEdus ElGestor = new AccesoADatos.GestorDeInventarioEdus();
            return ElGestor.ModificarSerieEquiposSalienteApi(ElEquipo);
        }


    }
}
