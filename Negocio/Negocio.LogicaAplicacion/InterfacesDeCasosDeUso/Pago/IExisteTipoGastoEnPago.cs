using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago
{
    public interface IExisteTipoGastoEnPago
    {
        public bool ExisteTipoGastoPorId(int id);
    }
}
