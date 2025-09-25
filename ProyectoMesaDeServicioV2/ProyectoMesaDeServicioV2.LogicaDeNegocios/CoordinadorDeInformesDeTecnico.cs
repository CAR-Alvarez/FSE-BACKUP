using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeInformesDeTecnico
    {

        public List<Models.InformeDelTecnico> ObtenerInformes(int idTiquete) {

            AccesoADatos.GestorDeInformesDeTecnico ElGestor = new AccesoADatos.GestorDeInformesDeTecnico();
            return ElGestor.ObtenerInformes(idTiquete);
        }

        public void RegistroDeInforme(Models.InformeDelTecnico ElNuevoInforme) {
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInforme = new AccesoADatos.GestorDeInformesDeTecnico();
            ElNuevoInforme.Estado = (int)EstadoDelInforme.Registrada;
            ElGestorDeInforme.Agregar(ElNuevoInforme);
        }

        public List<Models.Models_TiquetesTerminados.TiquetesTerminados> ListaDeTerminadosApi(int IdTecnico)
        {
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDetecnicos = new AccesoADatos.GestorDeInformesDeTecnico();
            List<Models.Models_TiquetesTerminados.TiquetesTerminados> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesTerminadosAPI(IdTecnico);
            return LaListaDeAsignaciones;
        }

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerTiqueteTerminadoApi(int id)
        {

            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiquete = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInformes = new AccesoADatos.GestorDeInformesDeTecnico();

            ElTiquete = ElGestorDeInformes.ObtenerTiqueteTerminadoAPI(id);

            return ElTiquete;
        }

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteDiferidoAPI(int idTiquete, int idTecnico)
        {

            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiquete = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInformes = new AccesoADatos.GestorDeInformesDeTecnico();

            ElTiquete = ElGestorDeInformes.ObtenerDetallesTiqueteDiferidoTecnicoAPI(idTiquete, idTecnico);

            return ElTiquete;
        }

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteDiferidoMesaAPI(int idTiquete, int idTecnico)
        {

            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiquete = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInformes = new AccesoADatos.GestorDeInformesDeTecnico();

            ElTiquete = ElGestorDeInformes.ObtenerDetallesTiqueteDiferidoMesaAPI(idTiquete, idTecnico);

            return ElTiquete;
        }

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteEsperaPartesAPI(int idTiquete, int idTecnico)
        {

            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiquete = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInformes = new AccesoADatos.GestorDeInformesDeTecnico();

            ElTiquete = ElGestorDeInformes.ObtenerDetallesTiqueteEsperaPartesAPI(idTiquete, idTecnico);

            return ElTiquete;
        }

        public Models.InformeDelTecnico ObtenerInformeInsertado(String detalles, String observaciones, String tipoRegistro)
        {
            AccesoADatos.GestorDeInformesDeTecnico ElGestorDeInformes = new AccesoADatos.GestorDeInformesDeTecnico();
            return ElGestorDeInformes.ObtenerInformeInsertado(detalles, observaciones, tipoRegistro);
        }
    }
}
