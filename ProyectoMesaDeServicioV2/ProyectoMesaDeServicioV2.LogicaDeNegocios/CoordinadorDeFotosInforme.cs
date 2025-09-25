using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeFotosInforme
    {
        public String AgregarFotosAlInforme(List<Models.FotosInforme> LaListaDeFotosDelInforme)
        {
            AccesoADatos.GestorDeFotosInforme ElGestorDeFotos = new AccesoADatos.GestorDeFotosInforme();
            return ElGestorDeFotos.AgregarFotosAlInforme(LaListaDeFotosDelInforme);
        }
    }
}
