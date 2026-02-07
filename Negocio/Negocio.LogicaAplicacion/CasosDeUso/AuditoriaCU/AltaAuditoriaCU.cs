using Negocio.Entidades;
using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Auditoria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.AuditoriaCU
{
    public class AltaAuditoriaCU : IAltaAuditoria
    {
        private IAuditoriaRepositorio _repositorio;
        public AltaAuditoriaCU(IAuditoriaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void AgregarAuditoria(Auditoria auditoria)
        {
            _repositorio.Add(auditoria);
        }
    }
}
