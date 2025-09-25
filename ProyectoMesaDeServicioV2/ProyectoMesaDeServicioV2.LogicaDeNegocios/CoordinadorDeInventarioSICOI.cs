using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeInventarioSICOI
    {
        public List<Models.ProyectosSICOI> ObtenerProyectos()
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerProyectos();
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.EdificiosSICOI> ObtenerEdificios()
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerEdificios();
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.EdificiosSICOI> ObtenerEdificios(String ACTIVO, String SERIE)
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerEdificios(ACTIVO, SERIE);
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.PisosSICOI> ObtenerPisos(int Edificio)
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerPisos(Edificio);
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public void AgregarInventario(ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElNuevoInventario, int Usuario)
        {

            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            ElGestor.AgregarInventario(ElNuevoInventario, Usuario);
        }
        public Models.Inventario.InventarioSugerido ObtenerRegistroInventario(String ACTIVO, String SERIE)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerRegistroInventario(ACTIVO, SERIE);
        }
        public int ObtenerIDPiso(int Edificio)
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerIdPisos(Edificio);
            }
            catch (Exception e)
            {
                return 0;
            }
        }

        public List<Models.Inventario.Modelos> ObtenerModelos(String ACTIVO, String SERIE)
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerModelos(ACTIVO, SERIE);
            }
            catch (Exception e)
            {
                return null;
            }
        }


        public Models.Historial.HistoricoDelInventario ObtenerUltimaEntradaUsuario(int IdUsuario)
        {
            try
            {
                AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
                return ElGestor.ObtenerUltimaEntradaUsuario(IdUsuario);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public String ObtenerUltimoRegistroUsuario(int IdUsuario)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerUltimoRegistroUsuario(IdUsuario);
        }
        public Models.Inventario.InventarioSugerido ObtenerInventarioAnteriorxUsuario(int IdUsuario)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerInventarioAnteriorxUsuario(IdUsuario);
        }

        public int ObtenerIdfamiliaxModelo(int Modelo)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerIdfamiliaxModelo(Modelo);
        }

        // public List<Models.InventarioDelEquipo> ObtenerSeriesPorUsuario(int IdUsuario)
        public List<Models.Solicitud_Cliente> ObtenerSeriesPorUsuario(int IdUsuario)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerSeriesPorUsuario(IdUsuario);
        }
        public List<Models.Solicitud_Cliente> ObtenerSeriesPorContrato(String Contrato)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerSeriesPorProyecto(Contrato);
        }

        public List<Models.ModelosEquipos> ObtenerModelosxProyecto(int Proyecto)
        {
            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ObtenerModelosPorProyecto(Proyecto);
        }
        public bool ActualizaInventario(ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElNuevoInventario)
        {

            AccesoADatos.GestorDeInventarioSICOI ElGestor = new AccesoADatos.GestorDeInventarioSICOI();
            return ElGestor.ACTUALIZA_INVENTARIO(ElNuevoInventario);
        }
    }
}
