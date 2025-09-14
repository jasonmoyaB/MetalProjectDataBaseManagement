using System.Web.Mvc;


namespace Proyecto_FInal_G5_KN.ActionFilters
{
    public class FiltroAdministrador : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var contexto = filterContext.HttpContext;
            if (contexto.Session["IdRol"].ToString() != "3")

                filterContext.Result = new RedirectResult("~/Home/Main");


            base.OnActionExecuting(filterContext);
        }
    }
}
