using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using Negocio.LogicaAplicacion.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.Pago
{
    public class AltaUnicoCU : IAltaUnico
    {
        private IPagoRepositorio _repositorio;
        public AltaUnicoCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void AgregarPagoUnico(PagoDTO pagoUnico)
        {
            _repositorio.Add(PagoMapper.ToUnico(pagoUnico));
        }
    }
}
