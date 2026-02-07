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
    public class ListadoMensualPagosCU : IListadoMensualDePagos
    {
        private IPagoRepositorio _repositorio;

        public ListadoMensualPagosCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public IEnumerable<PagoDTO> ListadoMensualDePagos(int mes, int anio)
        {
          IEnumerable<Negocio.Entidades.Pago> retorno = _repositorio.FindByMesYAnio(mes, anio);
            return retorno.Select(
                pago => PagoMapper.ToDto(pago)
                );
        }
    }
}
