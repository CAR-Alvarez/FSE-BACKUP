using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeTecnicos
    {
        public Models.Tecnico ObtenerTecnico(int id)
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            return ElGestorDeTecnicos.ObtenerTecnico(id);
        }
        public List<Models.Tecnico> ObtenerTodosLosTecnicos()
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            return ElGestorDeTecnicos.ObtenerTodosLosTecnicos();
        }

        public void AgregarTecnico(Models.Tecnico ElNuevoTecnico)
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            ElNuevoTecnico.Estado = (int)EstadoDelTecnico.Disponible;
            ElGestorDeTecnicos.AgregarTecnico(ElNuevoTecnico);


            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos2 = new AccesoADatos.GestorDeTecnicos();
            ElGestorDeTecnicos2.AgregarRolTecnico(ElNuevoTecnico);

        }

        public void ActualizarTecnico(Models.Tecnico ElTecnico)
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            Models.Tecnico ElTecnicoBuscado = new Models.Tecnico();

            ElGestorDeTecnicos.ActualizarTecnico(ElTecnico);

        }

        public void EliminarTecnico(int id)
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            Models.Tecnico ElTecnicoBuscado = new Models.Tecnico();

            ElTecnicoBuscado = ElGestorDeTecnicos.ObtenerTecnico(id);

            ElTecnicoBuscado.Estado = (int)EstadoDelTecnico.Eliminado;
            ElGestorDeTecnicos.CambioDeEstado(ElTecnicoBuscado);

        }

        public Models.Usuarios ObtenerUsuarioTecnico(String Cedula) {
            Models.Usuarios ElUsuarioTecnico = new Models.Usuarios();

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios= new AccesoADatos.GestorDeUsuarios();
            return ElUsuarioTecnico = ElGestorDeUsuarios.ObtenerUsuarioTecnico(Cedula); 
        }

        public int ObtenerIdTecnicoConIdUsuario(int IdUsuario) {
            AccesoADatos.GestorDeTecnicos ElGestor = new AccesoADatos.GestorDeTecnicos();
            return ElGestor.ObtenerIdTecnicoConIdUsuario(IdUsuario);
        }

        public String ObtenerNombreDelTecnico(int IdTecnico) {
            AccesoADatos.GestorDeTecnicos ElGestor = new AccesoADatos.GestorDeTecnicos();
            return ElGestor.ObtenerNombreDelTecnico(IdTecnico);
        }

        public List<Models.Tecnico> ObtenerTecnicosNoAsignados(int NumeroDeTiquete)
        {

            AccesoADatos.GestorDeTecnicos ElGestorDeTecnicos = new AccesoADatos.GestorDeTecnicos();
            return ElGestorDeTecnicos.ObtenerTecnicosNoAsignados(NumeroDeTiquete);
        }

        public int ObtenerIdTecnicoConNombre(String NombreTecnico)
        {
            AccesoADatos.GestorDeTecnicos ElGestor = new AccesoADatos.GestorDeTecnicos();
            return ElGestor.ObtenerIdTecnicoConNombre(NombreTecnico);
        }

    }
}
