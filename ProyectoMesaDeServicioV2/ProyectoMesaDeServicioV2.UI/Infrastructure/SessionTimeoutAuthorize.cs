using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ProyectoMesaDeServicioV2.UI.Infrastructure
{
    public sealed class SessionTimeoutAuthorize : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!httpContext.Request.IsAuthenticated) return false;
            var user = httpContext.Session?["Usuario"] as string;
            return !string.IsNullOrWhiteSpace(user);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.Result = new HttpStatusCodeResult(401, "Session Timeout");
            }
            else
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Main", action = "SesionCaducada" })
                );
            }
        }
    }
}
