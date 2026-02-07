using Negocio.Exceptions;
using Negocio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Negocio.Entidades
{
    [Table("Equipos")]
    public class Equipo : IValidable
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del equipo es requerido")]
        public string Nombre { get; set; }

        public Equipo() { }
        public Equipo(string nombre)
        {
            this.Nombre = nombre;
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(this.Nombre))
            {
                throw new EquipoException("El nombre del equipo no puede estar vacío");
            }
        }
    }
}
