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
    public class AltaTipoGastoCU : IAltaTipoGasto
    {
        private ITipoGastoRepositorio _repositorio;
        private IAltaAuditoria _altaAuditoria;

        public AltaTipoGastoCU(ITipoGastoRepositorio repositorio, IAltaAuditoria altaAuditoria)
        {
            _repositorio = repositorio;
            _altaAuditoria = altaAuditoria;

        }

        public void AgregarTipoGasto(TipoGastoDTO tipoGasto, string email)
        {
            _repositorio.Add(TipoGastoMapper.FromDTO(tipoGasto));
            _altaAuditoria.AgregarAuditoria(new Entidades.Auditoria("Añadido de tipo de gasto con nombre: " + tipoGasto.Nombre, email));
        }
    }
}
