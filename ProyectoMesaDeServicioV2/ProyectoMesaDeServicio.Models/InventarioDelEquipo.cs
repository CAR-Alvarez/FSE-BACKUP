using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class InventarioDelEquipo
    {
        public int Id { get; set; }
        public int Tipo_Objeto { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "PROYECTO")]
        public int IdProyecto { get; set; }
        [Display(Name = "IDEDIFICIO")]
        public int IdEdificio { get; set; }
        [Display(Name = "IDPISO")]
        public int IdPiso { get; set; }
        [Display(Name = "N° PISO")]
        public String NumeroDePiso { get; set; }
        [Display(Name = "EQUIPO")]
        public int IdEquipo { get; set; }
        [Display(Name = "IP INTERNA")]
        public String IpInterna { get; set; }
        [Display(Name = "MONITOREABLE")]
        public Boolean Monitoreable { get; set; }
        [Display(Name = "FECHA DE ENTREGA")]
        public DateTime FechaDeEntrega { get; set; }
        [Display(Name = "N° ACTA")]
        public String NumeroDeActa { get; set; }
        [Display(Name = "PROGRAMATICA")]
        public String UnidadProgramatica { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "SALA")]
        public String Sala { get; set; }
        [Display(Name = "SKU")]
        public String SKU { get; set; }
        [Display(Name = "RACK")]
        public String Rack { get; set; }
        [Display(Name = "CONTRATO")]
        public int IdContrato { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "MODELO")]
        public int Modelo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        public int ID_Usuario { get; set; }
        public bool Confirmado { get; set; }
        public DateTime FechaDeRegistro { get; set; }



        [Display(Name = "OBSERVACION")]
        public int IdObservacion { get; set; }
        public int Tipo { get; set; }
        public String NombreO { get; set; }
        public String Adjunto { get; set; }
        [Display(Name = "NÚMERO TIQUETE")]
        //se agrega para verlo completo
        public int idTiquete { get; set; }
        [Display(Name = "NÚMERO TÉCNICO")]
        public int idTecnico { get; set; }
        [Display(Name = "NOMBRE TÉCNICO")]
        public string NombreTecnico { get; set; }
        [Display(Name = "FECHA ADJUNTO")]
        public DateTime FECHAHORA_ADJUNTO { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }
        public String Extension { get; set; }
        [Display(Name = "DETALLE DE CIERRE")]
        public String DetalleCierre { get; set; }

        public int Tipo_Viatico { get; set; }
        public String Consecutivo { get; set; }
        public String ISU { get; set; }
        public String Voucher { get; set; }
        public double Monto { get; set; }

        public int Id_Inventario { get; set; }
    }
    public class TiposEdificios
    {
        public int ID_Tipo { get; set; }
        public String NombreEdificio { get; set; }

    }
    public class TiposProyectos
    {
        public int ID_Tipo { get; set; }
        public String NombreProyecto { get; set; }

    }
    public class TiposPisos
    {
        public int ID_Tipo { get; set; }
        public String NombrePisos { get; set; }

    }
    public class TiposEquipos
    {
        public int ID_Tipo { get; set; }
        public String NombreTipo { get; set; }

    }
    public class MarcasEquipos
    {
        public int ID_Marca { get; set; }
        public String NombreMarca { get; set; }
    }
    public class FamiliasEquipos
    {
        public int ID_Familia { get; set; }
        public String NombreFamilia { get; set; }
    }
    public class ModelosEquipos
    {
        public int ID_Modelo { get; set; }
        public String NombreModelo { get; set; }
    }

}
