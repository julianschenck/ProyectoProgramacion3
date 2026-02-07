using Microsoft.AspNetCore.Mvc;
using Negocio.Exceptions;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using NegocioWebApp.Filters;
using System.Drawing;

namespace NegocioWebApp.Controllers
{
    public class PagoController : Controller
    {
        private IAltaRecurrente _altaRecurrente;
        private IAltaUnico _altaUnico;
        private IObtenerUsuarioPorId _obtenerUsuarioPorId;
        private IObtenerTipoGastos _obtenerTipoGastos;
        private IObtenerPagos _obtenerPagos;
        private IListadoMensualDePagos _listadoPagos;
        private IObtenerPagosMayorAMonto _obtenerPagosMayorAMonto;

        public PagoController(
            IAltaRecurrente altaRecurrente,
            IAltaUnico altaUnico,
            IObtenerUsuarioPorId obtenerUsuarioPorId,
            IObtenerTipoGastos obtenerTipoGastos,
            IObtenerPagos obtenerPagos,
            IListadoMensualDePagos listadoPagos,
            IObtenerPagosMayorAMonto obtenerPagosMayorAMonto
            )
        {
            _altaRecurrente = altaRecurrente;
            _altaUnico = altaUnico;
            _obtenerUsuarioPorId = obtenerUsuarioPorId;
            _obtenerTipoGastos = obtenerTipoGastos;
            _obtenerPagos = obtenerPagos;
            _listadoPagos = listadoPagos;
            _obtenerPagosMayorAMonto = obtenerPagosMayorAMonto;
        }

        [FiltroAutenticado]
        // GET: PagoController
        public ActionResult Index()
        {
            return View(_obtenerPagos.ObtenerPagos());
        }
        [FiltroAutenticado]
        // GET: PagoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        [FiltroAutenticado]
        // GET: PagoController/Create
        public ActionResult CreateRecurrente()
        {
            int? idLogueado = HttpContext.Session.GetInt32("usuarioId");
            UsuarioDTO dto = _obtenerUsuarioPorId.BuscarUsuarioPorId((int)idLogueado);
            ViewBag.UsuarioId = dto.Id;

            IEnumerable<TipoGastoDTO> tiposDeGasto = _obtenerTipoGastos.ObtenerTipoGastos();
            ViewBag.TiposDeGastos = tiposDeGasto;
            return View();
        }

        // POST: PagoController/Create  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateRecurrente(PagoDTO recurrenteDTO)
        {
            try
            {
                recurrenteDTO.Discriminator = "Recurrente";
                _altaRecurrente.AgregarPagoRecurrente(recurrenteDTO);
                TempData["Mensaje"] = "Pago recurrente creado con éxito";
                return RedirectToAction(nameof(Index));
            }
            catch (PagoException pex)
            {
                ViewBag.Error = pex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
        [FiltroAutenticado]
        public ActionResult CreateUnico(int idUsuario)
        {
            int? idLogueado = HttpContext.Session.GetInt32("usuarioId");
            UsuarioDTO dto = _obtenerUsuarioPorId.BuscarUsuarioPorId((int)idLogueado);
            ViewBag.UsuarioId = dto.Id;

            IEnumerable<TipoGastoDTO> tiposDeGasto = _obtenerTipoGastos.ObtenerTipoGastos();
            ViewBag.TiposDeGastos = tiposDeGasto;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateUnico(PagoDTO unicoDTO)
        {
            try
            {
                unicoDTO.Discriminator = "Unico";
                _altaUnico.AgregarPagoUnico(unicoDTO);
                TempData["Mensaje"] = "Pago único creado con éxito";
                return RedirectToAction(nameof(Index));
            }
            catch (PagoException pex)
            {
                ViewBag.Error = pex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
        [FiltroAutenticado]
        [FiltroRolGerente]
        public ActionResult ListadoMensualPagos(string mensaje)
        {
            ViewBag.Error = mensaje;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ListadoMensualPagos(int mes, int anio)
        {
            try
            {
                if (mes <= 0 || anio <= 0)
                {
                    ViewBag.Error = "Los campos de mes y año son obligatorios.";
                    return View();
                }
                IEnumerable<PagoDTO> listaPagos = _listadoPagos.ListadoMensualDePagos(mes, anio);
                if (listaPagos != null && listaPagos.Count() > 0)
                {
                    return View(listaPagos);
                }
                else
                {
                    ViewBag.Error = "No se encontraron pagos en ese mes y ese año.";
                }
            }
            catch (PagoException pex)
            {
                ViewBag.Error = pex;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex;
                return View();
            }

            return View();
        }
        [FiltroAutenticado]
        [FiltroRolGerente]
        public ActionResult UsuariosPorMontoPago(string mensaje)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UsuariosPorMontoPago(double montoPago)
        {
            try
            {
                if (montoPago <= 0)
                {
                    ViewBag.Error = "El monto del pago es obligatorio";
                    return View();
                }

                IEnumerable<PagoDTO> listaPagos = _obtenerPagosMayorAMonto.ObtenerPagosSuperioresAMonto(montoPago);
                if (listaPagos != null && listaPagos.Count() > 0)
                {
                    return View(listaPagos);
                } else
                {
                    ViewBag.Error = "No se encontraron usuarios con pagos superiores al monto dado.";
                }
            }
            catch (PagoException pex)
            {
                ViewBag.Error = pex;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex;
                return View();
            }

            return View();
        }
        [FiltroAutenticado]
        // GET: PagoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PagoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [FiltroAutenticado]
        [FiltroRolGerente]
        // GET: PagoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PagoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
