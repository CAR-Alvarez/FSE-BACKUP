using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeServicios
    {
        public List<Models.Servicio> ObtenerServicioPorDepartamento(int id)
        {

            AccesoADatos.GestorDeServicios ElGestorDeServicios = new AccesoADatos.GestorDeServicios();
            return ElGestorDeServicios.ObtenerServicioPorDepartamento(id);
        }
        public List<Models.Servicio> ObtenerServiciosPorId(int id)
        {

            AccesoADatos.GestorDeServicios ElGestorDeServicios = new AccesoADatos.GestorDeServicios();
            return ElGestorDeServicios.ObtenerServiciosPorId(id);
        }
        public List<Models.Servicio> ObtenerTodosLosServicios()
        {

            AccesoADatos.GestorDeServicios ElGestorDeServicios = new AccesoADatos.GestorDeServicios();
            return ElGestorDeServicios.ObtenerTodosLosServicios();
        }
        public void AgregarServicio(Models.Servicio ElNuevoServicio)
        {

            AccesoADatos.GestorDeServicios ElGestorDeServicios = new AccesoADatos.GestorDeServicios();
            ElGestorDeServicios.AgregarServicio(ElNuevoServicio);
        }
        public List<Models.ServicioParaSolicitudes> ObtenerTodosLosServiciosParaSolicitudes()
        {
            AccesoADatos.GestorDeServicios ElGestorDeServicios = new AccesoADatos.GestorDeServicios();
            List<Models.Servicio> LaListaDeServicios =  ElGestorDeServicios.ObtenerTodosLosServicios();
            List<Models.ServicioParaSolicitudes> LaListaParaSolicitudes = new List<Models.ServicioParaSolicitudes>();
            foreach (var item in LaListaDeServicios)
            {
                Models.ServicioParaSolicitudes ElServicio = new Models.ServicioParaSolicitudes();
                ElServicio.Id = item.Id;
                ElServicio.Nombre = item.Nombre;
                LaListaParaSolicitudes.Add(ElServicio);
            }
            
            return LaListaParaSolicitudes;
        }
    }
}
