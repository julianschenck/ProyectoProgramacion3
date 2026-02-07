using Negocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario
{
    public interface IExisteEmail
    {
        public bool ExisteEmail(Email email);
    }
}
