using Negocio.Entidades;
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
    public class AltaRecurrenteCU : IAltaRecurrente
    {
        private IPagoRepositorio _repositorio;
        public AltaRecurrenteCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public void AgregarPagoRecurrente(PagoDTO pagoRecurrente)
        {
            Recurrente recurrente = PagoMapper.ToRecurrente(pagoRecurrente);
            _repositorio.Add(recurrente);
        }
    }
}
