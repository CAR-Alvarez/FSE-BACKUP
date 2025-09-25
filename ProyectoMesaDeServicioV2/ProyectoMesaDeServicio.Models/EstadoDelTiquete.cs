using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public enum EstadoDelTiquete
    {
        Registrada = 1,
        Asignada = 2,
        Vista = 3,
        EnProceso = 4,
        Atendiendo = 5,
        EnEspera = 6,
        EscaladoFabricante = 7,
        EscaladoJerarquico = 8,
        EscaladoFucional = 9,
        Terminada = 10,
        Anulada = 11,
        Cerrada = 12,
        PendienteFabricante=13,
        ProcesoCotizacion=14,
        CotizacionCliente=15,
        DetenidoCliente=16,
        CotizacionRechazada = 17,
        Nuevo = 18,
        EnTraslado = 19,
        CierreJefeTecnico= 20,
        ReprogramarAtencion = 21,
        Diferido=22,
        Cancelado= 23
    }
}
