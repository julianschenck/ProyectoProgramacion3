using Negocio.Enum;
using Negocio.Exceptions;
using Negocio.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.Entidades
{
    [Table("Pagos")]
    abstract public class Pago : IValidable
    {
        public int Id { get; set; }
        [Column("Metodo de Pago")]
        public MetodoPago MetodoPago { get; set; }

        [Column("Tipo de Gasto")]
        [ForeignKey(nameof(TipoGasto))] public int TipoGastoId { get; set; }
        public TipoGasto TipoGasto { get; set; }
        [ForeignKey(nameof(Usuario))] public int UsuarioId{ get; set; }
        public Usuario Usuario { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; }
        [Required(ErrorMessage = "El monto de pago es obligatorio.")]
        public double MontoPago { get; set; }
        public string Discriminator { get; set; }
        public Pago() { }
        public Pago(MetodoPago metodoPago, TipoGasto tipoGasto,
            Usuario usuario, string descripcion, double montoPago, string discriminator)
        {
            this.MetodoPago = metodoPago;
            this.TipoGasto = tipoGasto;
            this.Usuario = usuario;
            this.Descripcion = descripcion;
            this.MontoPago = montoPago;
            this.Discriminator = discriminator;
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(this.Descripcion) || MontoPago <= 0)
            {
                throw new PagoException("La descripción y el monto de pago son obligatorios.");
            }
        }

        public abstract double CalcularSaldoPendiente();
    }
}
