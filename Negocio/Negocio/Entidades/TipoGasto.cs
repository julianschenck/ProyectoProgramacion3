using Microsoft.EntityFrameworkCore;
using Negocio.Exceptions;
using Negocio.Interfaces;
using System.ComponentModel.DataAnnotations;
namespace Negocio.Entidades
{
    public class TipoGasto : IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; }
        public TipoGasto() { }
        public TipoGasto(string nombre, string descripcion)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(this.Nombre) || string.IsNullOrEmpty(this.Descripcion))
            {
                throw new TipoGastoException("El nombre y la descripción son obligatorios.");
            }
        }
    }
}
