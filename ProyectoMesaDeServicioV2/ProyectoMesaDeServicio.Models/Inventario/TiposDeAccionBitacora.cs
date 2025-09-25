using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public enum TiposDeAccionBitacora
    {
        AgregarEquipo=1,
        EditoDatosDelEquipo=2,
        CambioEstadoDelEquipo=3,
        AgregaNuevoTiquete=4,
        CambioUbicacion=5,
        CambioSerie=6
    }
}
