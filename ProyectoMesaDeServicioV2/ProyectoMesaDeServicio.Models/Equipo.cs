using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Equipo
    {
        public int ID { get; set; }
        [Display(Name = "CODIGO")]
        public String Codigo { get; set; }
        [Display(Name = "MARCA")]
        public string Marca { get; set; }
        [Display(Name = "MODELO")]
        public string Modelo { get; set; }
        [Display(Name = "SERIE")]
        public string Serie { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "NUMERO DE INGRESO")]
        public String NumeroDeIngreso { get; set; }
        [Display(Name = "TIPO")]
        public string Tipo { get; set; }
        [Display(Name = "FECHA DE INGRESO")]
        public DateTime FechaIngreso { get; set; }
        [Display(Name = "FECHA DE ENTREGA")]
        public DateTime FechaEntrega{ get; set; }
        [Display(Name = "VALOR DE COMPRA")]
        public String ValorDeCompra { get; set; }
        public int IdContrato { get; set; }
        public int  IdProyecto { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }

        //+++++++++++++++++++++++++++++++++
        public string PROYECTO { get; set; }
        public string EDIFICIO { get; set; }
        public string PISO { get; set; }
        public string SALA { get; set; }
        public string RACK { get; set; }
       
        public string FAMILIA { get; set; }
        public string NOMBRE { get; set; }
        public string ACTIVO { get; set; }
        public string MONITOREABLE { get; set; }
        public string UNIDADPROGRAMATICA { get; set; }
        public string ORDENSERVICIO { get; set; }
        public string IP_INTERNA { get; set; }
        public string NUMEROACTA { get; set; }
        public string NUMERO_PARTE { get; set; }
        public int CANTIDAD_DISPONIBLE { get; set; }
        public int CANTIDAD { get; set; }
        public string ESTADO_DESC { get; set; }
        public string FECHA_DEV_DESC { get; set; }
    }

    public class Marca {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public int Estado { get; set; }
        public int IdFamilia { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    }

    public class Modelo {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public int Estado { get; set; }
        public int IdMarca { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    }

    public class Familia {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public int Estado { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    } 
}
