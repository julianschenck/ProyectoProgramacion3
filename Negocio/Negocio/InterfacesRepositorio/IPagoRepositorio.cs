using Negocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.InterfacesRepositorio
{
    public interface IPagoRepositorio : IRepositorio<Pago>
    {
        public IEnumerable<Pago> FindByMesYAnio(int mes, int anio);
        public IEnumerable <Pago> BuscarPagoSuperiorAMonto(double monto);
        public bool ExisteTipoGastoPorId(int id);
    }
}
