using Negocio.Exceptions;
using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Auditoria;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto;
using Negocio.LogicaAplicacion.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.TipoGastoCU
{
    public class BorrarTipoGastoCU : IBorrarTipoGasto
    {
        private ITipoGastoRepositorio _repositorio;
        private IAltaAuditoria _altaAuditoria;
        private IExisteTipoGastoEnPago _existeTipoGasto;
        public BorrarTipoGastoCU(ITipoGastoRepositorio repositorio, IAltaAuditoria altaAuditoria,
            IExisteTipoGastoEnPago existeTipoGastoEnPago)
        {
            _repositorio = repositorio;
            _altaAuditoria = altaAuditoria;
            _existeTipoGasto = existeTipoGastoEnPago;
        }

        public void BorrarTipoGasto(int id, string email)
        {
            if (_existeTipoGasto.ExisteTipoGastoPorId(id))
            {
                throw new TipoGastoException("No se puede borrar este tipo de gasto ya que está en uso");
            }

            _repositorio.Remove(id);
            _altaAuditoria.AgregarAuditoria(new Entidades.Auditoria("Eliminado el tipo de gasto con id: " + id, email));
        }
    }
}
