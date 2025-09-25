using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeInventarioEquipos
    {
        public List<Models.InventarioDelEquipo> ObtenerTodosElInventarioEquipos()
        {

            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.ObtenerTodosElInventario();
        }

        public Models.InventarioDelEquipo ObtenerInventarioPorId(int id)
        {

            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.ObtenerInventarioPorId(id);
        }

        public void AgregarInventarioEquipos(Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            ElGestorDeInventarioEquipos.Agregar(ElNuevoInventarioEquipo);
        }


        /////////////////////////////////////// NUEVAS CONSULTAS A BD INVENTAROS: FONTHELPEDESK ///////////////////////////////////////

        public List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ObtenerListasParaInventario()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ListaDeInventarios = ElGestor.ObtenerListasParaInventario();
                return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ObtenerListadeSeries()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ListaDeInventarios = ElGestor.ObtenerListadeSeries();
            return ListaDeInventarios;
        }

        public bool CambiarEstado(int IdInventario, int Estado)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.CambiarEstado(IdInventario, Estado);

        }
        public List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ObtenerMarcas()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerMarcas();

        }
        public List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ObtenerMarcasF(int Tipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerMarcas(Tipo);

        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ObtenerTipos(int TipoEquipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerTipos(TipoEquipo);

        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ObtenerTipos()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerTipos();

        }
        public List<ProyectoMesaDeServicioV2.Models.Familia> ObtenerFamilias()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerFamilias();

        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEdificios> ObtenerEdificios(int ID_Proyecto)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerEdificios(ID_Proyecto);

        }
        public List<ProyectoMesaDeServicioV2.Models.TiposPisos> ObtenerPisos(int ID_Edificio)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerPisos(ID_Edificio);

        }
        public List<ProyectoMesaDeServicioV2.Models.TiposProyectos> ObtenerProyectos()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerProyectos();

        }
        public List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> ObtenerFamilias(int Marca, int Tipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerFamilias(Marca, Tipo);

        }
        public List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ObtenerModelos(int Familia)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerModelos(Familia);

        }
        public List<Models.Familia> ObtenerTodasLasFamilias()
        {

            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerFamilias();
        }
        public List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ObtenerTodosLosModelos()
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerTodosLosModelos();
        }
        public bool RegistroDeInventario_Sugerido(Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.RegistroDeInventario_Sugerido(ElNuevoInventarioEquipo);
        }
        public bool RegistroDeInventario_SugeridoD(Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.RegistroDeInventario_Sugerido(1, ElNuevoInventarioEquipo);
        }
        public int NuevoEquipoRegistrado(int Modelo, String Activo, int Usuario)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.NuevoEquipoRegistrado( Modelo, Activo, Usuario);
        }

        public String EstadoInventario(int IdInventario, String Tabla)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestorDeInventarioEquipos = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestorDeInventarioEquipos.EstadoInventario(IdInventario, Tabla);
        }

        public String RegistrarHistorial(Models.Historial.HistoricoDelInventario ElNuevoHistorico)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.RegistrarHistorial(ElNuevoHistorico);
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeInventario(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeInventario(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamilia(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeFamilia(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamiliaH(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeFamiliaH(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamiliaE(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeFamiliaE(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcas(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeMarcas(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcasH(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeMarcasH(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcasE(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeMarcasE(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelos(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeModelos(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelosH(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeModelosH(Dato);

        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelosE(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeModelosE(Dato);

        }
        public bool CambiarEstadoEquipoICE(int IdInventario, int Estado)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.CambiarEstadoEquipoICE(IdInventario, Estado);

        }
        public String ObtenerClientexSerie(String Serie)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerClientexSerie(Serie);
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeInventarioxSerie(String Dato)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerDatosDeInventarioxSerie(Dato);

        }

        public int ObtenerIDInventarioxSerieActivoNombre(String Serie, String Activo, String Nombre)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerIDInventarioxSerieActivoNombre(Serie, Activo, Nombre);
        }
        public int ObtenerIDModeloxSKU(String SKU)
        {
            AccesoADatos.GestorDeInventarioEquipos ElGestor = new AccesoADatos.GestorDeInventarioEquipos();
            return ElGestor.ObtenerIDModeloxSKU(SKU);
        }
    }
}
