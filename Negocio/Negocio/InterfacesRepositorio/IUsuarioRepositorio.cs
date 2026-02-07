using Negocio.Entidades;
using Negocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.InterfacesRepositorio
{
    public interface IUsuarioRepositorio : IRepositorio<Usuario>
    {
        public Usuario Login(string email, string contrasena);
        public bool ExisteEmail(Email email);
    }
}
