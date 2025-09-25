using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeEquipos
    {
        public List<Models.Equipo> ObtenerTodosLosEquipos(int IdContrato)
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerTodosLosEquipos(IdContrato);
        }

        public Models.Equipo ObtenerEquipo(String serie)
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerEquipo(serie);
        }
        public Models.Equipo ObtenerEquipoPorId(int Id)
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerEquipoPorId(Id);
        }
        public void AgregarEquipos(Models.Equipo ElNuevoEquipo)
        {
            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            ElGestorDeEquipos.Agregar(ElNuevoEquipo);
        }
        public List<Models.Familia> ObtenerFamilias()
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerFamilias();
        }
        public List<Models.Marca> ObtenerMarcas()
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerMarcas();
        }
        public List<Models.Modelo> ObtenerModelos()
        {

            AccesoADatos.GestorDeEquipos ElGestorDeEquipos = new AccesoADatos.GestorDeEquipos();
            return ElGestorDeEquipos.ObtenerModelos();
        }

        //METODOS BUSCADOR DE EQUIPOS
        public List<Models.Equipo> BuscarEquipos(String tipoEquipo, String Activo, String Serie,String Lugar,String NombreEquipo)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarEquipos(tipoEquipo, Activo, Serie,Lugar,NombreEquipo);
        }

        //BUSCAR LUGARES
        public List<Models.Equipo> BuscarLugar()
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarLugares();
        }
        //METODOS BUSCADOR DE CONSOLIDADO
        public List<Models.Equipo> BuscarConsolidado()
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarConsolidado();
        }
        public List<Models.Equipo> BuscarEquiposICE(String tipoEquipo, String Activo, String Serie, String Lugar, String NombreEquipo)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarEquiposICE(tipoEquipo, Activo, Serie, Lugar, NombreEquipo);
        }

        public List<Models.Equipo> BuscarEquiposxProyecto(String Activo, String Serie, String Usuario,String Contrato)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarEquiposxProyecto( Activo, Serie, Usuario,Contrato);
        }
        public List<Models.Equipo> BuscarEquiposProyecto(String tipoEquipo, String Activo, String Serie, String Lugar, String NombreEquipo,String Proyecto)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarEquiposX_Proyecto(tipoEquipo, Activo, Serie, Lugar, NombreEquipo,Proyecto);
        }
        public List<Models.Equipo> BuscarNumeroPartexModelo(String Modelo, String Usuario)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarNumeroPartexModelo(Modelo, Usuario);
        }
        public List<Models.Equipo> BuscarEquiposxModelo(String Modelo, String Usuario)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.BuscarEquiposxModelo(Modelo, Usuario);
        }
        public Models.Equipo Buscar_Equipo_Filtro(String Filtro, String Proyecto)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.Buscar_Equipo_Filtro(Filtro, Proyecto);
        }
        public Models.Equipo Buscar_Equipos( String Proyecto)
        {
            AccesoADatos.GestorDeEquipos_SICOI ElGestor = new AccesoADatos.GestorDeEquipos_SICOI();
            return ElGestor.Buscar_Equipo(Proyecto);
        }
    }
}
