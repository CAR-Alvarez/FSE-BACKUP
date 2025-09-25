using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeContactenos
    {
        public List<Models.Contactenos> ObtenerListaDeContactenos()
        {
            AccesoADatos.GestorDeContactenos ElGestor = new AccesoADatos.GestorDeContactenos();
            List<Models.Contactenos> ListaDeContactenos = ElGestor.ObtenerContactenosEnRegistrado();
            return ListaDeContactenos;
        }
        public List<Models.Contactenos> ObtenerListaDeContactenoAtendidos(DateTime FechaDelMes)
        {
            AccesoADatos.GestorDeContactenos ElGestor = new AccesoADatos.GestorDeContactenos();
            List<Models.Contactenos> ListaDeContactenos = ElGestor.ObtenerContactenosEnAtendido(FechaDelMes);
            return ListaDeContactenos;
        }

        public void Agregar(Models.Contactenos Contactenos)
        {
            AccesoADatos.GestorDeContactenos ElGestor = new AccesoADatos.GestorDeContactenos();
            Contactenos.Estado = (int)EstadoDeContactenos.Registrado;
            ElGestor.Agregar(Contactenos);
        }

        public void CambiarEstadoAtendido(int Id)
        {

            AccesoADatos.GestorDeContactenos ElGestor = new AccesoADatos.GestorDeContactenos();
            Models.Contactenos Contactenos = ElGestor.ObtenerContactenos(Id);
            Contactenos.Estado = (int)EstadoDeContactenos.Atendido;
            ElGestor.ActualizarEstado(Contactenos);
        }
    }
}
