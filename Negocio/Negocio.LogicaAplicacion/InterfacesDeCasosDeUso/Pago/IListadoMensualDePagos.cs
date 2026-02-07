using Negocio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago
{
    public interface IListadoMensualDePagos
    {
        public IEnumerable<PagoDTO> ListadoMensualDePagos(int mes, int anio);
    }
}
