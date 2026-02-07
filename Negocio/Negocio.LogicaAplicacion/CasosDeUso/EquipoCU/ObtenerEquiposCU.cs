using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Equipo;
using Negocio.LogicaAplicacion.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.EquipoCU
{
    public class ObtenerEquiposCU : IObtenerEquipos
    {
        private IEquipoRepositorio _repositorio;
        public ObtenerEquiposCU(IEquipoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public IEnumerable<EquipoDTO> ObtenerEquipos()
        {
            IEnumerable<Entidades.Equipo> retorno =
               _repositorio.FindAll();
            return retorno.Select(
                equipo => EquipoMapper.ToDTO(equipo)
            );
        }
    }
}
