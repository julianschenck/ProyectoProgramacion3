using Microsoft.EntityFrameworkCore;
using Negocio.Entidades;
using Negocio.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.ValueObjects
{
    [Owned]
    public class Email  
    {
        public string Correo { get; set; }

        public Email() {  }
        public Email(string correo)
        {
            this.Correo = correo;
        }

        public Email GenerarEmail(string nombre, string apellido)
        {
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
            {
                throw new UsuarioException("Los campos de nombre y apellido son obligatorios.");
            }

            Email email = new Email();

            if (nombre.Length > 3 && apellido.Length > 3)
            {
                email.Correo = nombre.Substring(0, 3) + apellido.Substring(0, 3) + "@laempresa.com";
            } else
            {
                email.Correo = nombre + apellido + "@laempresa.com";
            }
            return email;
        }

        public string GenerarEmailRepetido()
        {
            Random random = new Random();
            int numero = random.Next(1000, 9999);

            string correo = this.Correo;
            int arroba = this.Correo.IndexOf("@");

            string nombreUsuarioCorreo = this.Correo.Substring(0, arroba);
            string dominioEmpresa = this.Correo.Substring(arroba);

            return this.Correo = nombreUsuarioCorreo + numero + dominioEmpresa;
        } 
    }
}
