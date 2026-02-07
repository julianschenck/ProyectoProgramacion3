using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Auditoria;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto;
using Negocio.LogicaAplicacion.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.TipoGastoCU
{
    public class EditarTipoGastoCU : IEditarTipoGasto
    {
        private ITipoGastoRepositorio _repositorio;
        private IAltaAuditoria _altaAuditoria;
        
        public EditarTipoGastoCU(ITipoGastoRepositorio repositorio, IAltaAuditoria altaAuditoria)
        {
            _repositorio = repositorio;
            _altaAuditoria = altaAuditoria;
        }

        public void EditarTipoGasto(TipoGastoDTO tipoGasto, string email)
        {
            _repositorio.Update(TipoGastoMapper.FromDTO(tipoGasto));
            _altaAuditoria.AgregarAuditoria(new Entidades.Auditoria("Editado del tipo de gasto con id: " + tipoGasto.Id, email));
        }
    }
}
