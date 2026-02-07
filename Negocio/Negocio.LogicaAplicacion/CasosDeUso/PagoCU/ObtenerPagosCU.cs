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

namespace Negocio.LogicaAplicacion.CasosDeUso.PagoCU
{
    public class ObtenerPagosCU : IObtenerPagos
    {
        private IPagoRepositorio _repositorio;
        public ObtenerPagosCU(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public IEnumerable<PagoDTO> ObtenerPagos()
        {
            IEnumerable<Negocio.Entidades.Pago> retorno =
               _repositorio.FindAll();
            return retorno.Select(
                pago => PagoMapper.ToDto(pago)
            );
        }
    }

        

     
    }
