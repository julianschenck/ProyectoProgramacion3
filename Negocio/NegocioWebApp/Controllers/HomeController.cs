using Microsoft.AspNetCore.Mvc;
using Negocio.Entidades;
using Negocio.Exceptions;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using NegocioWebApp.Filters;

namespace NegocioWebApp.Controllers
{
    public class HomeController : Controller
    {
        private ILogin _loginCU;
        public HomeController(ILogin loginCU)
        {
            _loginCU = loginCU;

        }

        [FiltroAutenticado]
        public IActionResult Index(string mensaje)
        {
            ViewBag.Error = mensaje;
            return View();
        }
        public IActionResult Login(string mensaje)
        {
            ViewBag.Error = mensaje;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string contrasena)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contrasena))
                {
                    ViewBag.Error = "Los campos de email y contraseña no pueden estar vacíos";
                    return View();
                }
                UsuarioDTO logueado = _loginCU.Login(email, contrasena);
                HttpContext.Session.SetString("usuario", logueado.Nombre);
                HttpContext.Session.SetString("email", logueado.Email);
                HttpContext.Session.SetInt32("usuarioId", logueado.Id);
                HttpContext.Session.SetInt32("rol", (int)logueado.Rol);
                return RedirectToAction("Index");
            }
            catch (UsuarioException ue)
            {
                ViewBag.Error = ue.Message;
                return View();
            }
            catch (Exception e)
            {
                ViewBag.Error = "Error inesperado.";
                return View();
            }
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("usuarioId") != null)
            {
                HttpContext.Session.Clear();
            }
            return RedirectToAction("Login");
        }
    }
}
