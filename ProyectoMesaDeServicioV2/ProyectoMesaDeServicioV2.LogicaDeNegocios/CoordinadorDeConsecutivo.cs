using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeConsecutivo
    {
        public int ObtenerConsecutivo()
        {
            AccesoADatos.GestorDeConsecutivo ElGestor = new AccesoADatos.GestorDeConsecutivo();
            return ElGestor.ObtenerConsecutivo();
        }
        public void DevolverConsecutivoPreventa()
        {
            AccesoADatos.GestorDeConsecutivo ElGestor = new AccesoADatos.GestorDeConsecutivo();
            ElGestor.DevolverConsecutivoPreventa();
        }
    }
}
