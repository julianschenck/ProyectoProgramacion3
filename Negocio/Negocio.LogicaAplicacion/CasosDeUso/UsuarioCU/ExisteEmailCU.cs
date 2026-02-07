using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;
using Negocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.CasosDeUso.UsuarioCU
{
    public class ExisteEmailCU : IExisteEmail
    {
        private IUsuarioRepositorio _repositorio;

        public ExisteEmailCU(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public bool ExisteEmail(Email email)
        {
           return _repositorio.ExisteEmail(email);
        }
    }
}
