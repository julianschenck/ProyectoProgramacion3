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
    public class ObtenerPagoPorIdCU : IObtenerPagoPorId
    {
        private IPagoRepositorio _repositorio;
        public ObtenerPagoPorIdCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio; 
        }
        public PagoDTO BuscarPagoPorId(int id)
        {
            return PagoMapper.ToDto(_repositorio.FindById(id));  
        }
    }
}
