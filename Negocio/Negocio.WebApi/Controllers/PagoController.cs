using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;

namespace Negocio.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        public IObtenerPagoPorId _obtenerPagoPorId;

        public PagoController(IObtenerPagoPorId obtenerPagoPorId)
        {
            _obtenerPagoPorId = obtenerPagoPorId;
        }

        [HttpGet("{id}")]
        public PagoDTO Get(int id)
        {
            return _obtenerPagoPorId.BuscarPagoPorId(id);
        }
    }
}
