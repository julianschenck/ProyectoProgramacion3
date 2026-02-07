using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Negocio.Exceptions;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto;
using NegocioWebApp.Filters;

namespace NegocioWebApp.Controllers
{
    public class TipoGastoController : Controller
    {
        private IAltaTipoGasto _altaTipoGasto;
        private IBorrarTipoGasto _borrarTipoGasto;
        private IEditarTipoGasto _editarTipoGasto;
        private IObtenerTipoGastos _obtenerTipoGastos;
        private IObtenerTipoGastoPorId _obtenerTipoGastoPorId;

       public TipoGastoController(
           IAltaTipoGasto altaTipoGasto,
           IBorrarTipoGasto borrarTipoGasto,
           IEditarTipoGasto editarTipoGasto,
           IObtenerTipoGastos obtenerTipoGastos,
           IObtenerTipoGastoPorId obtenerTipoGastoPorId)
        {
            _altaTipoGasto = altaTipoGasto;
            _borrarTipoGasto = borrarTipoGasto;
            _editarTipoGasto = editarTipoGasto;
            _obtenerTipoGastos = obtenerTipoGastos;
            _obtenerTipoGastoPorId = obtenerTipoGastoPorId;
        }
        [FiltroAutenticado]
        [FiltroRolAdministrador]
        // GET: TipoGastoController
        public ActionResult Index()
        {
            return View(_obtenerTipoGastos.ObtenerTipoGastos());
        }
        [FiltroAutenticado]
        [FiltroRolAdministrador]
        // GET: TipoGastoController/Details/5
        public ActionResult Details(int id)
        {
            return View(_obtenerTipoGastoPorId.BuscarTipoGastoPorId(id));
        }
        [FiltroAutenticado]
        [FiltroRolAdministrador]
        // GET: TipoGastoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TipoGastoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TipoGastoDTO tipoGasto)
        {
            try
            {
                string emailLogueado = HttpContext.Session.GetString("email");
                _altaTipoGasto.AgregarTipoGasto(tipoGasto, emailLogueado);
                TempData["Mensaje"] = "Tipo de gasto creado con éxito";
                return RedirectToAction(nameof(Index));
            }
            catch (TipoGastoException tgex)
            {
                ViewBag.Error = tgex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
        [FiltroAutenticado]
        [FiltroRolAdministrador]
        // GET: TipoGastoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_obtenerTipoGastoPorId.BuscarTipoGastoPorId(id));
        }   

        // POST: TipoGastoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, TipoGastoDTO tp)
        {
            try
            {
                string emailLogueado = HttpContext.Session.GetString("email");
                _editarTipoGasto.EditarTipoGasto(tp, emailLogueado);
                TempData["Mensaje"] = "Tipo de gasto editado con éxito";
                return RedirectToAction(nameof(Index));
            }
            catch (TipoGastoException tgex)
            {
                ViewBag.Error = tgex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: TipoGastoController/Delete/5
        [FiltroAutenticado]
        [FiltroRolAdministrador]
        public ActionResult Delete(int id)
        {
            return View(_obtenerTipoGastoPorId.BuscarTipoGastoPorId(id));
        }

        // POST: TipoGastoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                string emailLogueado = HttpContext.Session.GetString("email");
                _borrarTipoGasto.BorrarTipoGasto(id, emailLogueado);
                TempData["Mensaje"] = "Tipo de gasto eliminado con éxito";
                return RedirectToAction(nameof(Index));
            }
            catch (TipoGastoException tgex)
            {
                ViewBag.Error = tgex.Message;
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
