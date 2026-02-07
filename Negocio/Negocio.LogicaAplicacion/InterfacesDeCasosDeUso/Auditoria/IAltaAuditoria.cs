using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Auditoria
{
    public interface IAltaAuditoria
    {
        public void AgregarAuditoria(Entidades.Auditoria auditoria);
    }
}
