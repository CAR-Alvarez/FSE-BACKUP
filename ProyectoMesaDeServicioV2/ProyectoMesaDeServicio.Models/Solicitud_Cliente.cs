using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Solicitud_Cliente
    {
        public String CorreoElectronicoUsuario { get; set; }
        [Display(Name = "NÚMERO DE SOLICITUD")]
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int Consecutivo { get; set; }
        [Display(Name = "N° DE PROYECTO")]
        public String NumeroDeProyecto { get; set; }
        [Display(Name = "EMPRESA")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DEL CONTACTO")]
        public String NombreDelCliente { get; set; }
        [Display(Name = "APELLIDOS DEL CONTACTO")]
        public String ApellidoDelCliente { get; set; }
        [Display(Name = "CONTRATO")]
        public String NumeroDeContrato { get; set; }
        [Display(Name = "EMAIL")]
        public String CorreoElectronico { get; set; }
        [Display(Name = "TELEFONO")]
        public String TelefonoEmpresa { get; set; }
        [Display(Name = "EXTENSION")]
        public String ExtensionEmpresa { get; set; }
        [Display(Name = "LUGAR DE ATENCION")]
        public String LugarDeAtencion { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "TÍTULO")]
        public String Titulo { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        public int FK_SUCURSAL { get; set; }
        [Display(Name = "MARCA")]
        public String Marca { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "TIQUETE")]
        public String IdTiquete { get; set; }
        [Display(Name = "ESTADO ATENCIÓN")]
        public String EstadoTiquete { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }

        [Display(Name = "NOMBRE DEL EQUIPO")]
        public String Nombre_Equipo { get; set; }
        [Display(Name = "TIPO DE PETICIÓN")]
        public String TipoDePeticion { get; set; }
        [Display(Name = "SERVICIO")]
        public String Servicio { get; set; }
        [Display(Name = "ELEMENTO REPORTADO (para elementos que no tengan número de activo)")]
        public String ElementoReportado { get; set; }
        [Display(Name = "LÍNEA DE CONECTIVIDAD")]
        public int LineaConectividad { get; set; }
        [Display(Name = "LÍNEA VIRTUAL")]
        public int LineaVirtual { get; set; }
        [Display(Name = "FECHA Y HORA EN LA QUE SE RECIBIRÁ AL TÉCNICO")]
        public DateTime FechaRecibeTecnico { get; set; }
        [Display(Name = "NOMBRE DEL FUNCIONARIO QUE RECIBIRÁ AL TÉCNICO")]
        public String FuncionarioRecibeTecnico { get; set; }
        [Display(Name = "NÚMERO TELÉFONO DEL FUNCIONARIO QUE RECIBIRÁ AL TÉCNICO")]
        public String TelFuncionarioRecibeTecnico { get; set; }

        public String Familia { get; set; }

    }
}
