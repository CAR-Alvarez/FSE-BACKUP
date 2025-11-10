using ProyectoMesaDeServicioV2.UI.Infrastructure;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new SessionTimeoutAuthorize());
        }
    }
}
