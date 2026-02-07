using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Negocio.Entidades;
using Negocio.Exceptions;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Equipo;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using Negocio.LogicaAplicacion.Mappers;
using Negocio.ValueObjects;
using NegocioWebApp.Filters;

namespace NegocioWebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private IAltaUsuario _altaUsuario;
        private IObtenerEquipos _obtenerEquipos;
        private IExisteEmail _existeEmail;

        public UsuarioController(
            IAltaUsuario altaUsuario,
            IObtenerEquipos obtenerEquipos,
            IExisteEmail existeEmail
            )
        {
            _altaUsuario = altaUsuario;
            _obtenerEquipos = obtenerEquipos;
            _existeEmail = existeEmail;
        }

        [FiltroAutenticado]
        [FiltroRolAdministradorOGerente]
        // GET: UsuarioController
        public ActionResult Index()
        {
            return View();
        }

        [FiltroAutenticado]
        [FiltroRolAdministradorOGerente]
        // GET: UsuarioController/Create
        public ActionResult Create()
        {
            IEnumerable<EquipoDTO> equipos = _obtenerEquipos.ObtenerEquipos();
            ViewBag.Equipos = equipos;
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsuarioDTO usuarioDTO)
        {
            try
            {
                Email emailVerificar = new Email().GenerarEmail(usuarioDTO.Nombre, usuarioDTO.Apellido);

                if (_existeEmail.ExisteEmail(emailVerificar))
                {
                    usuarioDTO.Email = emailVerificar.GenerarEmailRepetido().ToLower();
                }
                else
                {
                    usuarioDTO.Email = emailVerificar.Correo.ToLower();
                }

                _altaUsuario.AgregarUsuario(usuarioDTO);
                TempData["Mensaje"] = "Usuario creado con éxito. Email generado: " + usuarioDTO.Email;
                return RedirectToAction("Index", "Home");
            }
            catch (UsuarioException uex)
            {
                ViewBag.Error = uex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}
