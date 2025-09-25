using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class LoginAPIController : ApiController
    {

        [HttpGet]
        [ActionName("getUserInfo")]
        // GET: api/LoginAPI
        public int GetLogin(string Correo, string Clave)
        {

            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios Coordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                int CondicionDeApi = 0;
                int IdTecnico = 0;
                int IdUsuario = Coordinador.ValidarUsuarioAPI(Correo, Clave);

                if (IdUsuario == 0)
                {
                    CondicionDeApi = 0;
                }
                else if (IdUsuario != 0)
                {
                    IdTecnico = CoordinadorDeTecnicos.ObtenerIdTecnicoConIdUsuario(IdUsuario);
                    CondicionDeApi = IdTecnico;
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones();
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.IniciaSesion;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Usuarios;
                    ElCoordinadorDeHistorial.RegistrarInicioDeSesion(ElHistorial);
                    ///////////////////////////////////////
                }

                return CondicionDeApi;

            }
            catch (Exception Error)
            {
                return 0;
            }
        }

        [HttpGet]
        [ActionName("getUserInfo")]
        // GET: api/LoginAPI
        public ProyectoMesaDeServicioV2.Models.Usuarios GetLogin(string Correo, string Clave, int Token)
        {
            ProyectoMesaDeServicioV2.Models.Usuarios usuario = null;
            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios Coordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                int CondicionDeApi = 0;
                int IdTecnico = 0;
                usuario = Coordinador.ValidarUsuarioAPI(Correo, Clave, 1);

                if (usuario.ID == 0)
                {
                    CondicionDeApi = 0;
                }
                else
                {
                    CondicionDeApi = usuario.ID_Tecnico;
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones();
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = usuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.IniciaSesion;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Usuarios;
                    ElCoordinadorDeHistorial.RegistrarInicioDeSesion(ElHistorial);
                    ///////////////////////////////////////
                }
                return usuario;
            }
            catch (Exception Error)
            {
                return null;
            }
        }
    }
}
