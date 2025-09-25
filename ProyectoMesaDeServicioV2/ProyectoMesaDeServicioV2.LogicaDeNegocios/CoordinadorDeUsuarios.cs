using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeUsuarios
    {


        public Models.Usuarios ValidarUsuario(String Nombre, String Clave) {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();

            return ElGestorDeUsuarios.EsValido(Nombre,Clave);

        }  
        public void RegistrarUsuario(Models.Usuarios ElNuevoUsuario) {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            ElNuevoUsuario.Estado = (int)EstadoDelUsuario.Activo;
            ElGestorDeUsuarios.AgregarUsuario(ElNuevoUsuario);

        }
        public String Encriptar(String Clave)
        {
            String result = String.Empty;
            byte[] encryted = System.Text.Encoding.Unicode.GetBytes(Clave);
            result = Convert.ToBase64String(encryted);
            return result;
        }
        public String DesEncriptar(String Clave)
        {
            String result = String.Empty;
            byte[] decryted = Convert.FromBase64String(Clave);
            result = System.Text.Encoding.Unicode.GetString(decryted);
            return result;
        }
        public void CambioClave(Models.Usuarios ElUsuario) {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            ElGestorDeUsuarios.CambioDeClave(ElUsuario);
        }
        public int ValidarUsuarioAPI(String Correo, String Clave) {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            return ElGestorDeUsuarios.EsValidoApi(Correo,Clave);
        }
        public ProyectoMesaDeServicioV2.Models.Usuarios ValidarUsuarioAPI(String Correo, String Clave,int Token)
        {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            return ElGestorDeUsuarios.EsValidoApi(Correo, Clave, Token);
        }
        public List<Models.Usuarios> ObtenerTecnicoSinAsignar()
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuariosTecnicosSinAsignar();
        }
        public void CambiarEstadoPorCedula(Models.Usuarios ElUsuario)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            ElUsuario.Estado = (int)EstadoDelUsuario.ActivoAsignado;
            ElGestor.CambioDeEstadoPorCedula(ElUsuario);
        }
        public Models.Usuarios ObtenerUsuario(String CorreoUsuario)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioPorCorreo(CorreoUsuario);
        }
        //busca el id del tecnico usando el usuario
        public Models.Tecnico ObtenerTecnicoUsuario(String CorreoUsuario)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerTecnicoUsuarioPorCorreo(CorreoUsuario);
        }

        public Models.Usuarios ObtenerUsuarioPorID(int IdUsuario)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioPorID(IdUsuario);
        }
        public List<Models.Usuarios> ObtenerTodosLosUsuarios()
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerTodosLosUsuarios();
        }
        public Models.Usuarios ObtenerUsuarioNumeroEmpleado(string numeroDeEmpleado)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            return ElGestorDeUsuarios.ObtenerUsuario(numeroDeEmpleado);
        }
        public Models.Usuarios ObtenerUsuarioCorreo(string CORREO)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            return ElGestorDeUsuarios.ObtenerUsuarioCorreo(CORREO);
        }


        public String ActualizarUsuario(int usuario, Models.Usuarios ElUsuario)
        {
            try
            {
                AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();


                ElGestorDeUsuarios.ActualizarUsuario(usuario, ElUsuario);
                return "Se ha actualizado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }
        public String ActivarInactivarUsuario(int usuario, Models.Usuarios ElUsuario)
        {
            try
            {
                AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();


                ElGestorDeUsuarios.ActivarInactivarUsuario(usuario, ElUsuario);
                return "Se ha realizado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }
        /////////////////////////////////////////////////////////USUARIO EXTERNO
        ///
        public Models.UsuariosExternos ValidarUsuarioExterno(String Nombre, String Clave)
        {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();

            return ElGestorDeUsuarios.EsValidoClienteExterno(Nombre, Clave);

        }
        public void RegistrarUsuarioExterno(Models.UsuariosExternos ElNuevoUsuario)
        {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
            ElNuevoUsuario.Estado = (int)EstadoDelUsuario.Activo;
            ElGestorDeUsuarios.AgregarUsuarioExterno(ElNuevoUsuario);

        }
        public Models.UsuariosExternos ObtenerUsuarioExterno(String CorreoUsuario)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioExternoPorCorreo(CorreoUsuario);
        }
        public List<Models.Usuarios> ObtenerUsuariosConsultoresActivos()
        {
            AccesoADatos.GestorDeUsuarios Elgestor = new AccesoADatos.GestorDeUsuarios();
            return Elgestor.ObtenerUsuariosConsultoresActivos();
        }
        public List<Models.Usuarios> ObtenerUsuariosJefesTecnicos()
        {
            AccesoADatos.GestorDeUsuarios Elgestor = new AccesoADatos.GestorDeUsuarios();
            return Elgestor.ObtenerJefesTecnicos();
        }
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorPatron(String Patron) 
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioPorPatron(Patron);
        }

        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorNombre()
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioPorNombre();
        }
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorNombreSGS()
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerUsuarioPorNombreSGS();
        }

        public String EliminarUsuario(int id)
        {
            try
            {
                AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();
                Models.Usuarios ElUsuarioBuscado = new Models.Usuarios();


                ElUsuarioBuscado = ElGestorDeUsuarios.ObtenerUsuarioPorID(id);

                ElUsuarioBuscado.Estado = 2;
                ElGestorDeUsuarios.CambioDeEstado(ElUsuarioBuscado);
                return "Se ha eliminado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }

        }

        public int UsuarioRolCliente(int IdUsuario)
        {

            AccesoADatos.GestorDeUsuarios ElGestorDeUsuarios = new AccesoADatos.GestorDeUsuarios();

            return ElGestorDeUsuarios.UsuarioRolCliente(IdUsuario);

        }
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerNombreUsuarioPorCola(int IdUsuario, string Cola)
        {
            AccesoADatos.GestorDeUsuarios ElGestor = new AccesoADatos.GestorDeUsuarios();
            return ElGestor.ObtenerNombreUsuarioPorCola(IdUsuario, Cola);
        }
    }
}
