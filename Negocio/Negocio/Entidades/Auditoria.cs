using Negocio.Exceptions;
using Negocio.Interfaces;

namespace Negocio.Entidades
{
    public class Auditoria : IValidable
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Accion { get; set; }
        public string EmailAdmin { get; set; }

        public Auditoria(string accion, string emailAdmin)
        {
            Fecha = DateTime.Now;
            Accion = accion;
            EmailAdmin = emailAdmin;
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(this.Accion) || string.IsNullOrEmpty(this.EmailAdmin))
            {
                throw new AuditoriaException("La acción y el email son obligatorios.");
            }
        }
    }
}
