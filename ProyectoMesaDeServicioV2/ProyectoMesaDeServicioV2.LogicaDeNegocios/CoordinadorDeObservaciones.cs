using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeObservaciones
    {
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservaciones(int NumeroTiquete, int IdTecnico)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerObservacionesPorAsignacion(NumeroTiquete, IdTecnico);
        }


        public int ObtenerUltimaObservacion(int NumeroTiquete, int IdTecnico)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerUltimaObservacion(NumeroTiquete, IdTecnico);
        }
        public int ObtenerUltimaObservacionSolicitud(int Solicitud, int IdTecnico)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerUltimaObservacionSolicitud(Solicitud, IdTecnico);
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiquete(int NumeroTiquete)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerObservacionesPorTiquete(NumeroTiquete);
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiqueteDetalle(int NumeroTiquete, String IDObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerObservacionesPorTiqueteDetalle(NumeroTiquete, IDObservacion);
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiquete_Ultima_Observacion(int NumeroTiquete)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerObservacionesPorTiquete_Ultima_Observacion(NumeroTiquete);
        }
        public String AgregarObservacion(ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaNuevaObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            LaNuevaObservacion.Estado = 1;
            return ElGestor.AgregarTiempo(LaNuevaObservacion);

        }
        public String EliminarObservacion(int IdObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.EliminarObservacion(IdObservacion);

        }
        // public String AgregarAdjuntoObservacion(int IdObservacion, int Tipo, String Nombre, String Adjunto, int Tipo_Viatico, String Consecutivo,String Voucher, double Monto,int Id_Inventario)
        public String AgregarAdjuntoObservacion(int IdObservacion, int Tipo, String Nombre, String Adjunto, int Tipo_Viatico, String Consecutivo, String Voucher, double Monto, int ISU)
        {
            string Retorno = "";
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            if (Consecutivo.Length == 20)
            {
                if (!ElGestor.ExisteConsecutivoHacienda(Consecutivo, Monto))
                {
                    Retorno = ElGestor.AgregarAdjunto(IdObservacion, Tipo, Nombre, Adjunto, Tipo_Viatico, Consecutivo, Monto, Voucher,ISU);
                    //Retorno = ElGestor.AgregarAdjunto(IdObservacion, Tipo, Nombre, Adjunto, Tipo_Viatico, Consecutivo, Monto, Voucher);
                }
                else
                {
                    Retorno = "Ya Existe Consecutivo Registrado con el mismo monto.";
                }
            }
            else
            {
                //Retorno = ElGestor.AgregarAdjunto(IdObservacion, Tipo, Nombre, Adjunto, Tipo_Viatico, Consecutivo, Monto, Voucher, Id_Inventario);
                Retorno = ElGestor.AgregarAdjunto(IdObservacion, Tipo, Nombre, Adjunto, Tipo_Viatico, Consecutivo, Monto, Voucher, ISU);
            }
            return Retorno;

        }
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntoObservaciones(int IdObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerAdjuntoObservaciones(IdObservacion);
        }
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntoObservaciones(int IdObservacion, int IdAdjunto)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerAdjuntoObservaciones(IdObservacion, IdAdjunto);
        }
        public int EliminarAdjuntoObservaciones(int IdObservacion, int IdAdjunto)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.EliminarAdjuntoObservaciones(IdObservacion, IdAdjunto);
        }

        public int Cierre_CambioParte(int IdTiquete)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.Cierre_CambioParte(IdTiquete);
        }

        public int ObtenerTecnicoObservacion(int IdObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerTecnicoObservacion(IdObservacion);
        }
        public String AgregarObservacionSolicitud(ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaNuevaObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            LaNuevaObservacion.Estado = 1;
            return ElGestor.AgregarObservacionSolicitud(LaNuevaObservacion);

        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesSolicitud(int NumeroSolicitud, int IdTecnico, int tipoSolicitud)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerObservacionesPorAsignacionSolicitud(NumeroSolicitud, IdTecnico, tipoSolicitud);
        }

        public int ObtenerTiquetexOservacion(int IdObservacion)
        {
            AccesoADatos.GestorDeObservaciones ElGestor = new AccesoADatos.GestorDeObservaciones();
            return ElGestor.ObtenerTiquetexOservacion(IdObservacion);
        }
    }
}
