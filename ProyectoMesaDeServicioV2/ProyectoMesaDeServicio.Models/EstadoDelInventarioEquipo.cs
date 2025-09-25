using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public enum EstadoDelInventarioEquipo
    {
        Activo = 1,
        Inactivo = 2,
        Prestamo = 3,
        Reparando = 4,
        Contratado = 5
    }
}
