using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeRegistroDeTransporte
    {

        public List<ProyectoMesaDeServicioV2.Models.TiemposDeTraslado> ObtenerTiemposDeTrasladoPorAsignacion(int NumeroTiquete, int IdTecnico)
        {
            AccesoADatos.GestorDeHorasDeTrabajo ElGestor = new AccesoADatos.GestorDeHorasDeTrabajo();
            return ElGestor.ObtenerTiemposDeTrasladoPorAsignacion(NumeroTiquete, IdTecnico);
        }

        public String AgregarTiempo(ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElNuevoTiempo)
        {
            AccesoADatos.GestorDeHorasDeTrabajo ElGestor = new AccesoADatos.GestorDeHorasDeTrabajo();
            ElNuevoTiempo.Estado = 1;
            return ElGestor.AgregarTiempo(ElNuevoTiempo);

        }
        }
}
