using Negocio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto
{
    public interface IEditarTipoGasto
    {
        public void EditarTipoGasto(TipoGastoDTO tipoGasto, string email);
    }
}
