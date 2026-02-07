using Microsoft.EntityFrameworkCore;
using Negocio.Entidades;
using Negocio.Exceptions;
using Negocio.InterfacesRepositorio;

namespace AccesoDatos.EntityFramework.Repositorios
{
    public class RepositorioPagoEF : IPagoRepositorio
    {
        public NegocioContext _context;
        public RepositorioPagoEF(NegocioContext context)
        {
            _context = context;
        }
        public void Add(Pago obj)
        {
            obj.Validar();
            _context.Pagos.Add(obj);
            _context.SaveChanges();
        }

        public IEnumerable<Pago> FindAll()
        {
            return _context.Pagos;
        }

        public Pago FindById(int id)
        {
            Pago pago = _context.Pagos.Where(
                p => p.Id == id
            ).FirstOrDefault();

            if (pago == null)
            {
                throw new PagoException("No se encontró ese Pago por Id");
            }

            return pago;
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Pago obj)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Pago> FindByMesYAnio(int mes, int anio)
        {
            return _context.Pagos
                .Include(p => p.Usuario)
                .ThenInclude(u => u.NombreCompleto)
                .Include(p => p.TipoGasto)
                .Where(p =>
                    (p.Discriminator == "Unico" && ((Unico)p).FechaPago.Month == mes && ((Unico)p).FechaPago.Year == anio) ||
                    (p.Discriminator == "Recurrente" && ((Recurrente)p).FechaDesde.Month == mes && ((Recurrente)p).FechaDesde.Year == anio)
                )
                .ToList();
        }


        public IEnumerable<Pago> BuscarPagoSuperiorAMonto(double monto)
        {
           return _context.Pagos
            .Where(p => p.MontoPago > monto)
            .Include(p => p.Usuario)
            .GroupBy(p => p.UsuarioId)
            .Select(g => g.OrderByDescending(p => p.MontoPago).First())
            .ToList();
        }

        public bool ExisteTipoGastoPorId(int id)
        {
            return _context.Pagos.Any(p => p.TipoGastoId == id);
        }

    }
}
