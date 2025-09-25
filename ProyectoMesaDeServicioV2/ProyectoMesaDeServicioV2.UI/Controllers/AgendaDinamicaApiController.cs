using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AgendaDinamicaApiController : ApiController
    {
        [HttpGet]
        [Route("api/Get_Agenda_Dinamica")]
        public IHttpActionResult Get_Agenda_Dinamica()
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeAgendaDinamica ElCoordinador = new LogicaDeNegocios.CoordinadorDeAgendaDinamica();
                List<ProyectoMesaDeServicioV2.Models.AgendaDinamica> LaListaAgendaDinamica = new List<ProyectoMesaDeServicioV2.Models.AgendaDinamica>();
                LaListaAgendaDinamica = ElCoordinador.ObtenerDatosAgendaDinamica();
                if (LaListaAgendaDinamica.Count > 0)
                {
                    return Ok(new { LaListaAgendaDinamica, success = true });
                }
                else
                {
                    return Ok(new { message = "No existen datos", success = false });
                }


            }
            catch (Exception error)
            {
                 
                var responseContent = new
                {
                    error = "Imposible ejecutar su transacción: " + error.Message,
                    success = false
                };

                var response = Request.CreateResponse(HttpStatusCode.BadRequest, responseContent);

                return ResponseMessage(response);
            }

        }
        [HttpGet]
        [Route("api/Get_Estructuras_Organizacionales")]
        public IHttpActionResult Get_Estructuras_Organizacionales()
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeAgendaDinamica ElCoordinador = new LogicaDeNegocios.CoordinadorDeAgendaDinamica();
                List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.EstructuraOrganizacional> LaListaEstructurasOrganizacionales = new List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.EstructuraOrganizacional>();
                LaListaEstructurasOrganizacionales = ElCoordinador.ObtenerEstructurasOrganizacionales();
                if (LaListaEstructurasOrganizacionales.Count > 0)
                {
                    return Ok(new { LaListaEstructurasOrganizacionales, success = true });
                }
                else
                {
                    return Ok(new { message = "No existen estructuras organizacionales", success = false });
                }


            }
            catch (Exception error)
            {
            
                var responseContent = new
                {
                    error = "Imposible ejecutar su transacción: " + error.Message,
                    success = false
                };

                var response = Request.CreateResponse(HttpStatusCode.BadRequest, responseContent);

                return ResponseMessage(response);
            }

        }

        [HttpGet]
        [Route("api/Get_Lista_Tecnicos")]
        public IHttpActionResult Get_Lista_Tecnicos()
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeAgendaDinamica ElCoordinador = new LogicaDeNegocios.CoordinadorDeAgendaDinamica();
                List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.Tecnico> LaListaTecnicos= new List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.Tecnico>();
                LaListaTecnicos = ElCoordinador.ObtenerListaTecnicos();
                if (LaListaTecnicos.Count > 0)
                {
                    return Ok(new { LaListaTecnicos, success = true });
                }
                else
                {
                    return Ok(new { message = "No existen técnicos", success = false });
                }


            }
            catch (Exception error)
            {
                 
                var responseContent = new
                {
                    error = "Imposible ejecutar su transacción: " + error.Message,
                    success = false
                };

                var response = Request.CreateResponse(HttpStatusCode.BadRequest, responseContent);

                return ResponseMessage(response);
            }

        }
    }
}
