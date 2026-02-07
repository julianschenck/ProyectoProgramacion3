using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using Negocio.LogicaAplicacion.Mappers;

namespace NegocioWebApp.Filters
{
    public class FiltroRolAdministrador : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int? rolLogueado = context.HttpContext.Session.GetInt32("rol");
            if (rolLogueado == null || rolLogueado != (int)Negocio.Enum.Rol.Administrador)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { mensaje = "No tiene permisos de rol para esta acción." });
            }
            base.OnActionExecuting(context);
        }
    }
}
