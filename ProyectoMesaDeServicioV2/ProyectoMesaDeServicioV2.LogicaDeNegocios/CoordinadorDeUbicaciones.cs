using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeUbicaciones
    {
        public String RegistroDeUbicacionesTecnico(List<Models.Ubicacion> LasNuevasUbicaciones)
        {
            AccesoADatos.GestorDeUbicaciones ElGestorDeUbicaciones = new AccesoADatos.GestorDeUbicaciones();
            return ElGestorDeUbicaciones.AgregarUbicacionAPI(LasNuevasUbicaciones);
        }

        public Models.Ubicacion ObtenerUbicacionTecnico(string idDispositivo)
        {
            AccesoADatos.GestorDeUbicaciones ElGestorDeUbicaciones = new AccesoADatos.GestorDeUbicaciones();
            return ElGestorDeUbicaciones.ObtenerUbicacionPorDispositivo(idDispositivo);

        }

        public List<Models.Ubicacion> ObtenerRutaDelTecnico(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeUbicaciones ElGestorDeUbicaciones = new AccesoADatos.GestorDeUbicaciones();
            List<Models.Ubicacion> LaListaDeRuta = ElGestorDeUbicaciones.ObtenerUbicacionPorTiquete(NumeroDeTiquete);
            List<Models.Ubicacion> LaListaOrdenada = new List<Models.Ubicacion>();
            LaListaOrdenada = LaListaDeRuta.OrderByDescending(Ruta => Ruta.Id).ToList();
            return LaListaOrdenada;

        }
        public List<Models.Ubicacion> ObtenerListaDeUbicacionesPorDispositivo(string idDispositivo)
        {
            AccesoADatos.GestorDeUbicaciones ElGestorDeUbicaciones = new AccesoADatos.GestorDeUbicaciones();
            List<Models.Ubicacion> LaListaDeUbicaciones = ElGestorDeUbicaciones.ObtenerListaDeUbicacionPorDispositivo(idDispositivo);

            return LaListaDeUbicaciones;
        }

        public List<Models.Ubicacion> ObtenerListaDeDispositivos()
        {
            AccesoADatos.GestorDeUbicaciones ElGestorDeUbicaciones = new AccesoADatos.GestorDeUbicaciones();
            List<Models.Ubicacion> LaListaDeDispositvos = ElGestorDeUbicaciones.ObtenerListaDeDispositivos();

            return LaListaDeDispositvos;
        }
    }
}
