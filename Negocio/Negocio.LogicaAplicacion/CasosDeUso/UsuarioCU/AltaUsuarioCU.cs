using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.DTOs;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using Negocio.LogicaAplicacion.Mappers;
using Negocio.ValueObjects;

namespace Negocio.LogicaAplicacion.CasosDeUso.UsuarioCU
{
    public class AltaUsuarioCU : IAltaUsuario
    {
        private IUsuarioRepositorio _repositorio;

        public AltaUsuarioCU(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void AgregarUsuario(UsuarioDTO usuario)
        {
            _repositorio.Add(UsuarioMapper.FromDTO(usuario));
        }
    }
}
