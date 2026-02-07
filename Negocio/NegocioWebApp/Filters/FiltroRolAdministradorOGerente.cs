using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NegocioWebApp.Filters
{
    public class FiltroRolAdministradorOGerente : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int? rolLogueado = context.HttpContext.Session.GetInt32("rol");

            if (rolLogueado == null)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { mensaje = "No tiene permisos de rol para esta acción." });
            }

            if (rolLogueado != (int)Negocio.Enum.Rol.Administrador && rolLogueado != (int)Negocio.Enum.Rol.Gerente)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { mensaje = "No tiene permisos de rol para esta acción." });
            }

            base.OnActionExecuting(context);
        }
    }

}
