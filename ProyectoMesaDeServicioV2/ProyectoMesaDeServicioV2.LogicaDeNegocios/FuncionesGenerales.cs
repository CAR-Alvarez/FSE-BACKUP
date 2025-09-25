using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class FuncionesGenerales
    {

        public DateTime ObtenerFechaDelServidor() {
            DateTime LaFechaConHora = DateTime.Now;
            DateTime LafechaSinHora = DateTime.Now.Date;
            LafechaSinHora = LafechaSinHora.AddHours(LaFechaConHora.Hour);
            LafechaSinHora = LafechaSinHora.AddMinutes(LaFechaConHora.Minute);
            LafechaSinHora = LafechaSinHora.AddSeconds(LaFechaConHora.Second);
            DateTime LaFecha = LafechaSinHora;
            var cultureSource = new System.Globalization.CultureInfo("en-US", true).DateTimeFormat;
            return Convert.ToDateTime(LaFecha, cultureSource);
        }
        public String ObtenerClaveHashUsuario(String Identificador, String FechaDeLlegada)
        {
            String CadenaDeEncriptacion = "";
            byte[] ClaveTemporal;
            byte[] ClaveHash;
            ASCIIEncoding ASCCI = new ASCIIEncoding();
            MD5CryptoServiceProvider EncryptProvider = new MD5CryptoServiceProvider();

            CadenaDeEncriptacion = Identificador + "--:--" + FechaDeLlegada;
            ClaveTemporal = ASCCI.GetBytes(CadenaDeEncriptacion);
            ClaveHash = EncryptProvider.ComputeHash(ClaveTemporal);

            StringBuilder sOutput = new StringBuilder(ClaveHash.Length);
            for (int i = 0; i < ClaveHash.Length - 1; i++)
            {
                sOutput.Append(ClaveHash[i].ToString("X2"));
            }

            return sOutput.ToString();
        }
    }
    }

