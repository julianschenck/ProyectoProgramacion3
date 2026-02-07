using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.PagoCU
{
    public class ExisteTipoGastoEnPagoCU : IExisteTipoGastoEnPago
    {
        private IPagoRepositorio _repositorio;
        public ExisteTipoGastoEnPagoCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public bool ExisteTipoGastoPorId(int id)
        {
            return _repositorio.ExisteTipoGastoPorId(id);   
        }
    }
}
