using Negocio.Enum;
using Negocio.Exceptions;
using Negocio.Interfaces;
using Negocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.Entidades
{
    public class Usuario : IValidable
    {
        public int Id { get; set; }
        [Column("Nombre Completo")]
        public NombreCompleto NombreCompleto { get; set; }
        [StringLength(int.MaxValue, MinimumLength = 8, ErrorMessage = "La contraseña debe tener un mínimo de 8 caracteres.")]
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasena { get; set; }
        public Email Email { get; set; }
        public int EquipoId { get; set; }
        public Rol Rol { get; set; }

        public Usuario() { }
        public Usuario(NombreCompleto nombreCompleto, string contrasena, int equipoId, Rol rol)
        {
            this.NombreCompleto = nombreCompleto;
            this.Contrasena = contrasena;
            this.Email = new Email().GenerarEmail(nombreCompleto.Nombre, nombreCompleto.Apellido);
            this.EquipoId = equipoId;
            this.Rol = rol;
        }

        public void Validar()
        {
            if (this.NombreCompleto == null || string.IsNullOrEmpty(this.Contrasena) || 
                string.IsNullOrEmpty(this.NombreCompleto.Nombre) || string.IsNullOrEmpty(this.NombreCompleto.Apellido))
            {
                throw new UsuarioException("El usuario debe tener nombre, apellido y contraseña.");
            }
            if (this.Contrasena.Length < 8)
            {
                throw new UsuarioException("La contraseña debe tener un mínimo de 8 caracteres.");
            }
        }
    }
}
