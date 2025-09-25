using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeColas
    {

        public List<Models.Cola> ObtenerColas()
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
                return ElGestorDeColas.ObtenerTodasLasColas();
            } catch (Exception e) {
                return null;
            }
        }
        public Models.Cola ObtenerColaPorId(int IdCola)
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
                return ElGestorDeColas.ObtenerCola(IdCola);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.Cola> ObtenerColasPorCentroDeCostos(String CentroDeCostos)
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
                return ElGestorDeColas.ObtenerTodasLasColasPorCentroDeCostos(CentroDeCostos);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.Cola> ObtenerColasMantenimiento()
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
                return ElGestorDeColas.ObtenerTodasLasColasMantenimiento();
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<String> ObtenerNombreDeColas()
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();

                List<Models.Cola> laListaDeColas = ElGestorDeColas.ObtenerTodasLasColas();
                List<String> ListaDeNombresDeColas = new List<string>();

                foreach (var item in laListaDeColas)
                {
                    ListaDeNombresDeColas.Add(item.Nombre);
                }
                return ListaDeNombresDeColas;
            }
            catch (Exception error) {
                return null;
            }
        }

        public int ObtenerIdColaPorNombre(String NombreCola)
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
                Models.Cola LaCola = new Models.Cola();
                LaCola = ElGestorDeColas.ObtenerColaPorNombre(NombreCola);

                return LaCola.Id;
            }
            catch (Exception e) {
                return 0;
            }
        }

        public String ObtenerNombreDeCola(int Id)
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();

                return ElGestorDeColas.ObtenerNombreDeColaPorId(Id);
            }
            catch (Exception error) {
                return "Ha ocurrido un error. El error: " + error;
            }
            }

        public Models.Cola ObtenerDetallesDeCola(int Id)
        {
            Models.Cola LaCola= new Models.Cola();
            AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();

            LaCola = ElGestorDeColas.ObtenerDetalleDeCola(Id);

            return LaCola;
        }

        public void Agregar(Models.Cola LaNuevaCola)
        {
            try
            {
                AccesoADatos.GestorDeColas ElGestorDeDepartamentos = new AccesoADatos.GestorDeColas();
                LaNuevaCola.Estado = 1;
                ElGestorDeDepartamentos.Agregar(LaNuevaCola);
            } catch (Exception error) {
                String ElError = error.Message.ToString();
                
            }
        }

        public void EditarDetallesDeCola(Models.Cola LaCola)
        {

            AccesoADatos.GestorDeColas ElGestorDeColas = new AccesoADatos.GestorDeColas();
            ElGestorDeColas.EditarCola(LaCola);
        }


    }
}
