using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Negocio.Entidades;
using Negocio.InterfacesRepositorio;

namespace AccesoDatos.EntityFramework.Repositorios
{
    public class RepositorioAuditoriaEF : IAuditoriaRepositorio
    {
        public NegocioContext _context;
        public RepositorioAuditoriaEF(NegocioContext context)
        {
            _context = context;
        }
        public void Add(Auditoria obj)
        {
            obj.Validar();
            _context.Auditorias.Add(obj);
            _context.SaveChanges();
        }

        public IEnumerable<Auditoria> FindAll()
        {
            throw new NotImplementedException();
        }

        public Auditoria FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Auditoria obj)
        {
            throw new NotImplementedException();
        }
    }
}


