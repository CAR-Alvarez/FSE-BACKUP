using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
   public class CoordinadorDeEstados
    {

        public List<Models.Estados> ObtenerEstadosDePrioridad()
        {
            try
            {
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                return ElGestorDeEstados.ObtenerEstadosPrioridad();
            }
            catch (Exception error) {
                return null;
            }
        }
        public String ObtenerEstadosDePrioridadPorEstado(int Estado)
        {
            try
            {
                String NombreDelEstado = "";
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosPrioridad();
                foreach (var item in LaListaDeEstados)
                {
                    if (item.Valor == Estado)
                    {

                        NombreDelEstado = item.Nombre;
                        break;
                    }
                }
                return NombreDelEstado;
            }
            catch (Exception error) {
                return null;
            }
        }
        public List<Models.Estados> ObtenerEstadosDeCanal()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosCanal();
        }
        public List<Models.Estados> ObtenerEstadosDeTipoServicio()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosTipoDeServicio();
        }
        public List<Models.Estados> ObtenerEstadosTipoDePeticion()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosTipoDePeticion();
        }
        public List<Models.Estados> ObtenerClientes()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerClientes();
        }
        public String ObtenerEstadosTiquete(int Estado)
        {
            String NombreDelEstado = "";
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDelTiquete();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Valor==Estado) {

                    NombreDelEstado = item.Nombre;
                    break;
                }
            }
            return NombreDelEstado;
        }

        public List<Estados> ObtenerTodosEstadosTiquete()
        {
            
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDelTiquete();
            
            return LaListaDeEstados;
        }

        public List<Estados> ObtenerEstadosFiltroReporteMensual()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosFiltroReporteMensual();

            return LaListaDeEstados;
        }
        public String ObtenerPrioridadTiquete(int Prioridad)
        {
            String NombreDelEstado = "";
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosPrioridad();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Valor == Prioridad)
                {

                    NombreDelEstado = item.Nombre;
                    break;
                }
            }
            return NombreDelEstado;
        }

        public String ObtenerEstadosDeAsignacionDeTecnico(int Estado)
        {
            String NombreDelEstado = "";
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDeLaAsignacionDelTiquete();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Valor == Estado)
                {

                    NombreDelEstado = item.Nombre;
                    break;
                }
            }
            return NombreDelEstado;
        }

        public List<Models.Estados> ObtenerEstadosDeColas()
        {
            try
            {
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                return ElGestorDeEstados.ObtenerEstadosCola();
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public String ObtenerEstadosDeSolicitud(int Estado)
        {
            String NombreDelEstado = "";
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDeLaSolicitud();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Valor == Estado)
                {

                    NombreDelEstado = item.Nombre;
                    break;
                }
            }
            return NombreDelEstado;
        }

        public List<Models.Estados> ObtenerEstadosDelUsuario()
        {
            try
            {
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                return ElGestorDeEstados.ObtenerEstadosDelUsuario();
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public String ObtenerPorEstadosUsuarios(int Estado)
        {
            String NombreDelEstado = "";
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDelUsuario();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Valor == Estado)
                {

                    NombreDelEstado = item.Nombre;
                    break;
                }
            }
            return NombreDelEstado;
        }

        public int ObtenerEstadosDeSolicitudPorNombre(String NombreDelEstado)
        {
            int valor = 0;
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            List<Models.Estados> LaListaDeEstados = ElGestorDeEstados.ObtenerEstadosDeLaSolicitud();
            foreach (var item in LaListaDeEstados)
            {
                if (item.Nombre == NombreDelEstado)
                {

                    valor = item.Valor;
                    break;
                }
            }
            return valor;
        }
        //ESTADOS GENERALES

        public List<Models.Estados> ObtenerEstadosGenerales()
        {
            try
            {
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                return ElGestorDeEstados.ObtenerEstadosGenerales();
            }
            catch (Exception error)
            {
                return null;
            }
        }
        
        public List<Models.Estados> ObtenerEstadosGeneralesOrdenados(int id, String tabla)
        {
            try
            {
                AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
                return ElGestorDeEstados.ObtenerEstadosGeneralesOrdenados(id, tabla);
            }
            catch (Exception error)
            {
                return null;
            }
        }
        public List<Models.Estados> ObtenerEstadosMotivoEnPausa()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosMotivoEnPausa();
        }
        public List<Models.Estados> ObtenerEstadosMotivoDeCierre()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosMotivoDeCierre();
        }
        public List<Models.Estados> ObtenerEstadosMotivoDeCierreMesa()
        {

            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosMotivoDeCierreMesa();
        }

        public List<Models.Estados> ObtenerEstadosCasosCCSS()
        {
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosCasosCCSS();
        }

        public List<Models.Estados> ObtenerEstadosTIPOSCCSS()
        {
            AccesoADatos.GestorDeEstados ElGestorDeEstados = new AccesoADatos.GestorDeEstados();
            return ElGestorDeEstados.ObtenerEstadosTIPOSCCSS();
        }
    }
}
