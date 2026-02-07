using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using Negocio.LogicaAplicacion.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.PagoCU
{
    public class ObtenerPagosMayorAMontoCU : IObtenerPagosMayorAMonto
    {
        private IPagoRepositorio _repositorio;
        public ObtenerPagosMayorAMontoCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public IEnumerable<PagoDTO> ObtenerPagosSuperioresAMonto(double montoPago)
        {
            IEnumerable<Negocio.Entidades.Pago> retorno = _repositorio.BuscarPagoSuperiorAMonto(montoPago);
            return retorno.Select(
                pago => PagoMapper.ToDto(pago)
                );   
        }
    }
}
